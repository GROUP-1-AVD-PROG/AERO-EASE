using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace AeroEase
{
    public partial class Home : Form
    {
        private readonly Color BgLight = Color.FromArgb(244, 247, 250);
        private readonly Color SurfaceWhite = Color.White;
        private readonly Color TextDark = Color.FromArgb(15, 23, 42);
        private readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        private readonly Color AccentGold = Color.FromArgb(217, 155, 38);
        private readonly Color NavyDark = Color.FromArgb(15, 35, 75);
        private readonly Color BorderLight = Color.FromArgb(226, 232, 240);

        private Panel mainScrollPanel;
        private Panel destinationsSection;
        private Panel servicesSection;
        private Image heroImage;
        private string currentUser;

        public Home() : this(null)
        {
        }

        public Home(string loggedInUser)
        {
            currentUser = loggedInUser;
            InitializeComponent();
            SetupForm();
            BuildUI();
        }

        private void SetupForm()
        {
            Text = "AeroEase";
            Size = new Size(1366, 768);
            MinimumSize = new Size(1024, 700);
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgLight;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            FormClosed += (s, e) =>
            {
                if (heroImage != null)
                {
                    heroImage.Dispose();
                    heroImage = null;
                }
            };
        }

        private void BuildUI()
        {
            Controls.Clear();

            heroImage = LoadImageFile(@"image\bg.png");

            Panel navBar = CreateNavBar();
            Controls.Add(navBar);

            mainScrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BgLight
            };
            Controls.Add(mainScrollPanel);
            mainScrollPanel.BringToFront();

            int initialWidth = mainScrollPanel.ClientSize.Width > 0 ? mainScrollPanel.ClientSize.Width : ClientSize.Width;

            FlowLayoutPanel contentStack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Location = new Point(0, 0),
                Width = initialWidth,
                BackColor = BgLight
            };

            Panel heroSection = CreateHeroSection(initialWidth);
            destinationsSection = CreateDestinationsSection(initialWidth);
            servicesSection = CreateServicesSection(initialWidth);
            Panel perksSection = CreatePerksSection(initialWidth);
            Panel travelInfoSection = CreateTravelInfoSection(initialWidth);
            Panel ctaSection = CreateCtaSection(initialWidth);
            Panel footerSection = CreateFooterSection(initialWidth);

            void SyncSectionWidths()
            {
                int w = mainScrollPanel.ClientSize.Width > 0 ? mainScrollPanel.ClientSize.Width : ClientSize.Width;
                contentStack.Width = w;
                heroSection.Width = w;
                destinationsSection.Width = w;
                servicesSection.Width = w;
                perksSection.Width = w;
                travelInfoSection.Width = w;
                ctaSection.Width = w;
                footerSection.Width = w;
                heroSection.Invalidate();
            }

            mainScrollPanel.Resize += (s, e) => SyncSectionWidths();
            Shown += (s, e) => SyncSectionWidths();

            contentStack.Controls.AddRange(new Control[]
            {
                heroSection,
                destinationsSection,
                servicesSection,
                perksSection,
                travelInfoSection,
                ctaSection,
                footerSection
            });

            mainScrollPanel.Controls.Add(contentStack);
        }

        private Panel CreateNavBar()
        {
            Panel nav = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = SurfaceWhite,
                Padding = new Padding(48, 0, 48, 0)
            };

            nav.Paint += (s, e) =>
            {
                using (Pen border = new Pen(BorderLight, 1F))
                {
                    e.Graphics.DrawLine(border, 0, nav.Height - 1, nav.Width, nav.Height - 1);
                }
            };

            Label logoBadge = new Label
            {
                Text = "✈",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 204, 21),
                BackColor = NavyDark,
                Size = new Size(42, 42),
                Location = new Point(48, 17),
                TextAlign = ContentAlignment.MiddleCenter
            };
            MakeRounded(logoBadge, 10);

            Label brandName = new Label
            {
                Text = "AeroEase",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(98, 14)
            };

            Label brandTagline = new Label
            {
                Text = "Every Flight, A Better Experience",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(99, 47)
            };

            LinkLabel lnkHome = CreateNavLink("Home");
            LinkLabel lnkDestinations = CreateNavLink("Destinations");
            LinkLabel lnkServices = CreateNavLink("Services");

            Label lblAuthStatus = new Label
            {
                Text = string.IsNullOrWhiteSpace(currentUser) ? "" : $"Hi, {currentUser}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = AccentGold,
                AutoSize = true
            };

            Button btnLogin = new Button
            {
                Text = "Login",
                FlatStyle = FlatStyle.Flat,
                ForeColor = TextDark,
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(78, 38),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderColor = BorderLight;
            btnLogin.FlatAppearance.BorderSize = 1;
            MakeRounded(btnLogin, 8);

            Button btnRegister = new Button
            {
                Text = "Register",
                FlatStyle = FlatStyle.Flat,
                ForeColor = SurfaceWhite,
                BackColor = NavyDark,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(94, 38),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            MakeRounded(btnRegister, 8);

            btnLogin.Click += (s, e) =>
            {
                Login loginForm = new Login();
                loginForm.FormClosed += (sender2, args) => Close();
                loginForm.Show();
                Hide();
            };

            btnRegister.Click += (s, e) =>
            {
                Register registerForm = new Register();
                registerForm.FormClosed += (sender2, args) => Close();
                registerForm.Show();
                Hide();
            };

            lnkHome.Click += (s, e) =>
            {
                if (mainScrollPanel != null)
                {
                    mainScrollPanel.Visible = true;
                    mainScrollPanel.AutoScrollPosition = new Point(0, 0);
                }
            };

            lnkDestinations.Click += (s, e) =>
            {
                if (mainScrollPanel != null && destinationsSection != null)
                {
                    mainScrollPanel.Visible = true;
                    mainScrollPanel.ScrollControlIntoView(destinationsSection);
                }
            };

            lnkServices.Click += (s, e) =>
            {
                if (mainScrollPanel != null && servicesSection != null)
                {
                    mainScrollPanel.Visible = true;
                    mainScrollPanel.ScrollControlIntoView(servicesSection);
                }
            };

            void LayoutNavItems()
            {
                int rightX = nav.Width - 48;
                btnRegister.Location = new Point(rightX - btnRegister.Width, 19);
                btnLogin.Location = new Point(btnRegister.Left - btnLogin.Width - 10, 19);
                lblAuthStatus.Location = new Point(
                    Math.Max(240, btnLogin.Left - lblAuthStatus.PreferredWidth - 16),
                    28
                );

                int centerX = nav.Width / 2;
                lnkHome.Location = new Point(centerX - 125, 27);
                lnkDestinations.Location = new Point(centerX - 52, 27);
                lnkServices.Location = new Point(centerX + 55, 27);
            }

            nav.Resize += (s, e) => LayoutNavItems();
            nav.Controls.AddRange(new Control[]
            {
                logoBadge, brandName, brandTagline,
                lnkHome, lnkDestinations, lnkServices,
                lblAuthStatus, btnLogin, btnRegister
            });
            LayoutNavItems();

            return nav;
        }

        private LinkLabel CreateNavLink(string text)
        {
            LinkLabel link = new LinkLabel
            {
                Text = text,
                AutoSize = true,
                LinkBehavior = LinkBehavior.NeverUnderline,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                LinkColor = TextDark,
                ActiveLinkColor = AccentGold,
                VisitedLinkColor = TextDark,
                Cursor = Cursors.Hand
            };

            link.MouseEnter += (s, e) => link.LinkColor = AccentGold;
            link.MouseLeave += (s, e) => link.LinkColor = TextDark;

            return link;
        }

        private static Rectangle GetCoverRectangle(Size imageSize, Rectangle targetRect)
        {
            if (imageSize.Width <= 0 || imageSize.Height <= 0 || targetRect.Width <= 0 || targetRect.Height <= 0)
                return targetRect;

            float scale = Math.Max(
                (float)targetRect.Width / imageSize.Width,
                (float)targetRect.Height / imageSize.Height
            );

            int drawWidth = (int)Math.Ceiling(imageSize.Width * scale);
            int drawHeight = (int)Math.Ceiling(imageSize.Height * scale);
            int drawX = targetRect.X + (targetRect.Width - drawWidth) / 2;
            int drawY = targetRect.Y + (targetRect.Height - drawHeight) / 2;

            return new Rectangle(drawX, drawY, drawWidth, drawHeight);
        }

        private Panel CreateHeroSection(int width)
        {
            Panel hero = new Panel
            {
                Width = width,
                Height = 500,
                Margin = new Padding(0),
                BackColor = NavyDark
            };

            hero.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                if (heroImage != null)
                {
                    Rectangle coverRect = GetCoverRectangle(heroImage.Size, hero.ClientRectangle);
                    e.Graphics.DrawImage(heroImage, coverRect);

                    using (LinearGradientBrush overlay = new LinearGradientBrush(
                        hero.ClientRectangle,
                        Color.FromArgb(215, 15, 23, 42),
                        Color.FromArgb(110, 15, 35, 75),
                        LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(overlay, hero.ClientRectangle);
                    }
                }
                else
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        hero.ClientRectangle,
                        NavyDark,
                        Color.FromArgb(51, 92, 138),
                        LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(brush, hero.ClientRectangle);
                    }
                }
            };

            Label eyebrow = new Label
            {
                Text = "A BETTER WAY TO TRAVEL",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 204, 21),
                AutoSize = true,
                Location = new Point(90, 98),
                BackColor = Color.Transparent
            };

            Label headline = new Label
            {
                Text = "Discover the world.\r\nTravel with ease.",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = SurfaceWhite,
                AutoSize = true,
                Location = new Point(88, 130),
                BackColor = Color.Transparent
            };

            Label subcopy = new Label
            {
                Text = "Search flights, reserve your preferred seat, manage your booking,\r\nand explore top destinations effortlessly with AeroEase.",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(226, 232, 240),
                AutoSize = true,
                Location = new Point(90, 260),
                BackColor = Color.Transparent
            };

            Button btnPrimary = new Button
            {
                Text = "Explore Destinations  →",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = SurfaceWhite,
                BackColor = AccentGold,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(195, 44),
                Location = new Point(90, 326),
                Cursor = Cursors.Hand
            };
            btnPrimary.FlatAppearance.BorderSize = 0;
            MakeRounded(btnPrimary, 8);
            btnPrimary.Click += (s, e) =>
            {
                if (destinationsSection != null)
                    mainScrollPanel.ScrollControlIntoView(destinationsSection);
            };

            Button btnSecondary = new Button
            {
                Text = "View Services",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = SurfaceWhite,
                BackColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(138, 44),
                Location = new Point(298, 326),
                Cursor = Cursors.Hand
            };
            btnSecondary.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnSecondary.FlatAppearance.BorderSize = 1;
            MakeRounded(btnSecondary, 8);
            btnSecondary.Click += (s, e) =>
            {
                if (servicesSection != null)
                    mainScrollPanel.ScrollControlIntoView(servicesSection);
            };

            Label lblHighlights = new Label
            {
                Text = "✓  Schedule      ✓  Digital Tickets      ✓  Destination",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Location = new Point(90, 400),
                BackColor = Color.Transparent
            };

            hero.Controls.AddRange(new Control[]
            {
                eyebrow, headline, subcopy,
                btnPrimary, btnSecondary, lblHighlights
            });
            return hero;
        }

        private Image LoadImageFile(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            string[] candidates = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath),
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..", relativePath))
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    try
                    {
                        using (Image temp = Image.FromFile(candidate))
                        {
                            return new Bitmap(temp);
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        private Panel CreateDestinationsSection(int width)
        {
            int sideMargin = 90;

            Panel section = new Panel
            {
                Width = width,
                Height = 940,
                Padding = new Padding(sideMargin, 36, sideMargin, 36),
                BackColor = BgLight
            };

            Label eyebrow = new Label
            {
                Text = "EXPLORE SOMEWHERE NEW",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = AccentGold,
                AutoSize = true,
                Location = new Point(sideMargin, 34)
            };

            Label title = new Label
            {
                Text = "Popular destinations",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(sideMargin - 2, 56)
            };

            var famousPlaces = FamousPlace.GetPlaces();

            TableLayoutPanel grid = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 3,
                Location = new Point(sideMargin, 106),
                Size = new Size(Math.Max(640, width - (sideMargin * 2)), 785),
                BackColor = Color.Transparent
            };

            for (int col = 0; col < 4; col++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            for (int row = 0; row < 3; row++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            }

            for (int i = 0; i < famousPlaces.Count; i++)
            {
                FamousPlaceItem place = famousPlaces[i];
                Image destImage = LoadImageFile(place.ImagePath);
                Panel card = CreateDestinationCard(place.Name, place.Tagline, destImage, place.GradientTop, place.GradientBottom);
                int row = i / 4;
                int col = i % 4;
                card.Margin = new Padding(col == 0 ? 0 : 8, row == 0 ? 0 : 8, col == 3 ? 0 : 8, row == 2 ? 0 : 8);
                grid.Controls.Add(card, col, row);
            }

            section.Resize += (s, e) => grid.Width = Math.Max(640, section.Width - (sideMargin * 2));
            section.Controls.AddRange(new Control[] { eyebrow, title, grid });
            return section;
        }

        private Panel CreateDestinationCard(string placeName, string tagline, Image destImage, Color gTop, Color gBot)
        {
            Color borderCurrent = BorderLight;

            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceWhite,
                Cursor = Cursors.Hand
            };
            MakeRounded(card, 14);

            card.Paint += (s, e) =>
            {
                if (destImage == null)
                {
                    using (LinearGradientBrush bg = new LinearGradientBrush(
                        card.ClientRectangle, gTop, gBot, LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillRectangle(bg, card.ClientRectangle);
                    }
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(borderCurrent, 1.5F))
                {
                    Rectangle rect = card.ClientRectangle;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(borderPen, rect);
                }
            };

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = SurfaceWhite,
                Padding = new Padding(14, 8, 14, 8)
            };

            Label lblCity = new Label
            {
                Text = placeName,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TextDark,
                BackColor = Color.Transparent,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(200, 24),
                Location = new Point(14, 8)
            };

            Label lblSub = new Label
            {
                Text = tagline,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.Transparent,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(200, 20),
                Location = new Point(14, 34)
            };

            footer.Resize += (s, e) =>
            {
                lblCity.Width = Math.Max(40, footer.Width - 28);
                lblSub.Width = Math.Max(40, footer.Width - 28);
            };

            EventHandler onClick = (s, e) =>
            {
                using (FamousPlace famousForm = new FamousPlace(placeName, this))
                {
                    famousForm.ShowDialog(this);
                }
            };

            EventHandler onEnter = (s, e) =>
            {
                borderCurrent = AccentGold;
                card.Invalidate();
            };

            EventHandler onLeave = (s, e) =>
            {
                borderCurrent = BorderLight;
                card.Invalidate();
            };

            footer.Controls.AddRange(new Control[] { lblCity, lblSub });
            card.Controls.Add(footer);

            PictureBox pic = null;
            if (destImage != null)
            {
                pic = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = SurfaceWhite,
                    Cursor = Cursors.Hand
                };
                PictureBox coverPic = pic;
                coverPic.Paint += (s, e) =>
                {
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    Rectangle target = coverPic.ClientRectangle;
                    e.Graphics.SetClip(target);
                    e.Graphics.DrawImage(destImage, GetCoverRectangle(destImage.Size, target));
                };
                coverPic.Resize += (s, e) => coverPic.Invalidate();
                card.Controls.Add(pic);
                pic.BringToFront();
            }

            foreach (Control ctrl in new Control[] { card, footer, lblCity, lblSub })
            {
                ctrl.Click += onClick;
                ctrl.MouseEnter += onEnter;
                ctrl.MouseLeave += onLeave;
            }

            if (pic != null)
            {
                pic.Click += onClick;
                pic.MouseEnter += onEnter;
                pic.MouseLeave += onLeave;
            }

            return card;
        }

        private Panel CreateServicesSection(int width)
        {
            int sideMargin = 90;

            Panel section = new Panel
            {
                Width = width,
                Height = 330,
                Padding = new Padding(sideMargin, 36, sideMargin, 44),
                BackColor = SurfaceWhite
            };

            Label eyebrow = new Label
            {
                Text = "AEROEASE SERVICES",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = AccentGold,
                AutoSize = true,
                Location = new Point(sideMargin, 34)
            };

            Label title = new Label
            {
                Text = "Travel made simpler",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(sideMargin - 2, 56)
            };

            Label subtitle = new Label
            {
                Text = "Everything you need from flight discovery to trip planning in one place.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(sideMargin, 94)
            };

            TableLayoutPanel grid = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Location = new Point(sideMargin, 134),
                Size = new Size(Math.Max(640, width - (sideMargin * 2)), 152),
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var services = new[]
            {
                ("✈", "Flight Search", "Find flights and compare schedules easily."),
                ("❖", "Seat Selection", "Choose your preferred available seat."),
                ("🎫", "Digital Ticket", "View and print reservation details."),
                ("🧳", "Travel Packages", "Explore travel bundles with added perks.")
            };

            for (int i = 0; i < services.Length; i++)
            {
                var (icon, name, desc) = services[i];
                Panel card = CreateServiceCard(icon, name, desc);
                card.Margin = new Padding(i == 0 ? 0 : 8, 0, i == 3 ? 0 : 8, 0);
                grid.Controls.Add(card, i, 0);
            }

            section.Resize += (s, e) => grid.Width = Math.Max(640, section.Width - (sideMargin * 2));
            section.Controls.AddRange(new Control[] { eyebrow, title, subtitle, grid });
            return section;
        }

        private Panel CreateServiceCard(string icon, string name, string description)
        {
            Color borderCurrent = BorderLight;

            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 252, 255),
                Padding = new Padding(14),
                Cursor = Cursors.Hand
            };
            MakeRounded(card, 12);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(borderCurrent, 1.5F))
                {
                    Rectangle rect = card.ClientRectangle;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(borderPen, rect);
                }
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = AccentGold,
                BackColor = Color.FromArgb(254, 249, 235),
                Size = new Size(32, 32),
                Location = new Point(14, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };
            MakeRounded(lblIcon, 8);

            Label lblTitle = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TextDark,
                BackColor = Color.Transparent,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(54, 21)
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = TextMuted,
                BackColor = Color.Transparent,
                UseMnemonic = false,
                Size = new Size(200, 56),
                Location = new Point(14, 60)
            };

            EventHandler onClick = (s, e) =>
                MessageBox.Show($"{name}: {description}", "AeroEase Services");

            EventHandler onEnter = (s, e) =>
            {
                borderCurrent = AccentGold;
                card.BackColor = SurfaceWhite;
                card.Invalidate();
            };

            EventHandler onLeave = (s, e) =>
            {
                borderCurrent = BorderLight;
                card.BackColor = Color.FromArgb(250, 252, 255);
                card.Invalidate();
            };

            foreach (Control ctrl in new Control[] { card, lblIcon, lblTitle, lblDesc })
            {
                ctrl.Click += onClick;
                ctrl.MouseEnter += onEnter;
                ctrl.MouseLeave += onLeave;
            }

            card.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDesc });
            return card;
        }

        private Panel CreatePerksSection(int width)
        {
            int sideMargin = 90;

            Panel section = new Panel
            {
                Width = width,
                Height = 350,
                Margin = Padding.Empty,
                BackColor = BgLight
            };

            Label eyebrow = new Label
            {
                Text = "INCLUDED WITH EVERY BOOKING",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = AccentGold,
                AutoSize = true,
                Location = new Point(sideMargin, 34)
            };

            Label title = new Label
            {
                Text = "Perks you get, free",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(sideMargin - 2, 56)
            };

            Label subtitle = new Label
            {
                Text = "More value on every trip, with no hidden extras.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(sideMargin, 98)
            };

            TableLayoutPanel grid = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Location = new Point(sideMargin, 138),
                Size = new Size(Math.Max(640, width - (sideMargin * 2)), 176),
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var perks = new[]
            {
                ("★", "Free Seat Selection", "Pick your preferred available seat at no extra charge.", "FREE"),
                ("✉", "Free Digital Ticket", "Get your e-ticket instantly and view or print it anytime.", "FREE"),
                ("✔", "Free Carry-on Baggage", "Bring a 7 kg carry-on bag with every booking.", "FREE"),
                ("☎", "Free 24/7 Support", "Reach our team any time for booking help and updates.", "FREE")
            };

            for (int i = 0; i < perks.Length; i++)
            {
                var (glyph, name, desc, tag) = perks[i];
                Panel card = CreateInfoCard(glyph, name, desc, tag, false);
                card.Margin = new Padding(i == 0 ? 0 : 8, 0, i == 3 ? 0 : 8, 0);
                grid.Controls.Add(card, i, 0);
            }

            section.Resize += (s, e) => grid.Width = Math.Max(640, section.Width - (sideMargin * 2));
            section.Controls.AddRange(new Control[] { eyebrow, title, subtitle, grid });
            return section;
        }

        private Panel CreateTravelInfoSection(int width)
        {
            int sideMargin = 90;
            Color softText = Color.FromArgb(186, 200, 224);

            Panel section = new Panel
            {
                Width = width,
                Height = 370,
                Margin = Padding.Empty,
                BackColor = NavyDark
            };

            Label eyebrow = new Label
            {
                Text = "REMINDER FOR ALL PASSENGERS",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 204, 21),
                AutoSize = true,
                Location = new Point(sideMargin, 34)
            };

            Label title = new Label
            {
                Text = "Before you fly",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(sideMargin - 2, 56)
            };

            Label subtitle = new Label
            {
                Text = "A few quick reminders for everyone who wants to fly with us.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = softText,
                AutoSize = true,
                Location = new Point(sideMargin, 98)
            };

            TableLayoutPanel grid = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Location = new Point(sideMargin, 138),
                Size = new Size(Math.Max(640, width - (sideMargin * 2)), 190),
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 3; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var tips = new[]
            {
                ("1", "Arrive early", "Be at the airport at least 2 hours before your flight so you have time to check in and board."),
                ("2", "Keep your ID ready", "Bring a valid government-issued ID or passport, and your ticket details, for check-in."),
                ("3", "Pack smart", "Keep valuables and essentials in your carry-on, and check your baggage limit before you leave home.")
            };

            for (int i = 0; i < tips.Length; i++)
            {
                var (num, name, desc) = tips[i];
                Panel card = CreateInfoCard(num, name, desc, null, true);
                card.Margin = new Padding(i == 0 ? 0 : 8, 0, i == 2 ? 0 : 8, 0);
                grid.Controls.Add(card, i, 0);
            }

            section.Resize += (s, e) => grid.Width = Math.Max(640, section.Width - (sideMargin * 2));
            section.Controls.AddRange(new Control[] { eyebrow, title, subtitle, grid });
            return section;
        }

        private Panel CreateCtaSection(int width)
        {
            int sideMargin = 90;
            Color softText = Color.FromArgb(186, 200, 224);

            Panel section = new Panel
            {
                Width = width,
                Height = 240,
                Margin = Padding.Empty,
                BackColor = NavyDark
            };

            section.Paint += (s, e) =>
            {
                using (Pen divider = new Pen(Color.FromArgb(48, 78, 134), 1F))
                {
                    e.Graphics.DrawLine(divider, sideMargin, 0, Math.Max(sideMargin, section.Width - sideMargin), 0);
                }
            };

            Label cta = new Label
            {
                Text = "Ready for your next trip?",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(0, 44)
            };

            Label ctaSub = new Label
            {
                Text = "Sign in to search flights, choose your seat and get your ticket.",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = softText,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(0, 92)
            };

            Button btnBook = new Button
            {
                Text = "Book Now  →",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = NavyDark,
                BackColor = Color.FromArgb(250, 204, 21),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(190, 52),
                Location = new Point(0, 142),
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            MakeRounded(btnBook, 10);
            btnBook.Click += (s, e) =>
            {
                Login loginForm = new Login();
                loginForm.FormClosed += (sender2, args) => Close();
                loginForm.Show();
                Hide();
            };

            void CenterContent()
            {
                foreach (Control c in new Control[] { cta, ctaSub, btnBook })
                {
                    c.Left = Math.Max(0, (section.Width - c.Width) / 2);
                }
                section.Invalidate();
            }

            section.Resize += (s, e) => CenterContent();
            section.Controls.AddRange(new Control[] { cta, ctaSub, btnBook });
            CenterContent();
            return section;
        }

        private Panel CreateFooterSection(int width)
        {
            Panel footer = new Panel
            {
                Width = width,
                Height = 86,
                Margin = Padding.Empty,
                BackColor = Color.FromArgb(7, 20, 46)
            };

            footer.Paint += (s, e) =>
            {
                using (Pen divider = new Pen(Color.FromArgb(34, 58, 104), 1F))
                {
                    e.Graphics.DrawLine(divider, 0, 0, footer.Width, 0);
                }
            };

            Label lblCenter = new Label
            {
                Text = "AeroEase - 2026",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                UseMnemonic = false
            };

            Label lblTagline = new Label
            {
                Text = "Every Flight, A Better Experience",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(150, 168, 200),
                BackColor = Color.Transparent,
                AutoSize = true,
                UseMnemonic = false
            };

            void LayoutFooter()
            {
                int totalHeight = lblCenter.Height + 4 + lblTagline.Height;
                int top = Math.Max(0, (footer.Height - totalHeight) / 2);

                lblCenter.Location = new Point(Math.Max(0, (footer.Width - lblCenter.Width) / 2), top);
                lblTagline.Location = new Point(Math.Max(0, (footer.Width - lblTagline.Width) / 2), top + lblCenter.Height + 4);
                footer.Invalidate();
            }

            footer.Resize += (s, e) => LayoutFooter();
            footer.Controls.AddRange(new Control[] { lblCenter, lblTagline });
            LayoutFooter();
            return footer;
        }

        private Panel CreateInfoCard(string glyph, string title, string description, string tag, bool dark)
        {
            Color fill = dark ? Color.FromArgb(24, 48, 96) : SurfaceWhite;
            Color border = dark ? Color.FromArgb(48, 78, 134) : BorderLight;
            Color titleColor = dark ? Color.White : TextDark;
            Color descColor = dark ? Color.FromArgb(186, 200, 224) : TextMuted;
            Color tileColor = dark ? Color.FromArgb(250, 204, 21) : Color.FromArgb(254, 243, 199);
            Color glyphColor = dark ? NavyDark : AccentGold;
            Color borderCurrent = border;

            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = dark ? NavyDark : BgLight,
                Cursor = Cursors.Default
            };
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(card, true, null);

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = titleColor,
                BackColor = Color.Transparent,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(200, 24),
                Location = new Point(20, 78)
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = descColor,
                BackColor = Color.Transparent,
                AutoSize = false,
                UseMnemonic = false,
                Size = new Size(200, 70),
                Location = new Point(20, 108)
            };

            card.Resize += (s, e) =>
            {
                lblTitle.Width = Math.Max(40, card.Width - 40);
                lblDesc.Width = Math.Max(40, card.Width - 40);
                lblDesc.Height = Math.Max(20, card.Height - 108 - 12);
                card.Invalidate();
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                Rectangle body = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using (GraphicsPath path = RoundedPath(body, 14))
                using (SolidBrush fillBrush = new SolidBrush(fill))
                using (Pen borderPen = new Pen(borderCurrent, 1.5F))
                {
                    e.Graphics.FillPath(fillBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                Rectangle tile = new Rectangle(20, 20, 44, 44);
                using (GraphicsPath tilePath = RoundedPath(tile, 11))
                using (SolidBrush tileBrush = new SolidBrush(tileColor))
                {
                    e.Graphics.FillPath(tileBrush, tilePath);
                }

                using (Font glyphFont = new Font("Segoe UI Symbol", 15F, FontStyle.Bold))
                using (SolidBrush glyphBrush = new SolidBrush(glyphColor))
                using (StringFormat center = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    e.Graphics.DrawString(glyph, glyphFont, glyphBrush, new RectangleF(tile.X, tile.Y + 1, tile.Width, tile.Height), center);
                }

                if (!string.IsNullOrEmpty(tag))
                {
                    Rectangle pill = new Rectangle(card.Width - 20 - 54, 30, 54, 24);
                    using (GraphicsPath pillPath = RoundedPath(pill, 12))
                    using (SolidBrush pillBrush = new SolidBrush(AccentGold))
                    using (Font pillFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                    using (SolidBrush pillText = new SolidBrush(Color.White))
                    using (StringFormat center = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        e.Graphics.FillPath(pillBrush, pillPath);
                        e.Graphics.DrawString(tag, pillFont, pillText, pill, center);
                    }
                }
            };

            EventHandler onEnter = (s, e) =>
            {
                borderCurrent = AccentGold;
                card.Invalidate();
            };

            EventHandler onLeave = (s, e) =>
            {
                if (card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                    return;
                borderCurrent = border;
                card.Invalidate();
            };

            foreach (Control ctrl in new Control[] { card, lblTitle, lblDesc })
            {
                ctrl.MouseEnter += onEnter;
                ctrl.MouseLeave += onLeave;
            }

            card.Controls.AddRange(new Control[] { lblTitle, lblDesc });
            return card;
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void MakeRounded(Control ctrl, int radius)
        {
            void ApplyRegion()
            {
                if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
                using (GraphicsPath path = new GraphicsPath())
                {
                    int d = radius * 2;
                    Rectangle r = new Rectangle(0, 0, ctrl.Width, ctrl.Height);
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    ctrl.Region = new Region(path);
                }
            }

            ctrl.SizeChanged += (s, e) => ApplyRegion();
            ApplyRegion();
        }
    }
}