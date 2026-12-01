using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace AeroEase
{
    public partial class Register : Form
    {
        private readonly Color LeftPanelBg = Color.FromArgb(30, 46, 68);
        private readonly Color SurfaceWhite = Color.White;
        private readonly Color TextDark = Color.FromArgb(17, 24, 39);
        private readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        private readonly Color AccentGold = Color.FromArgb(217, 155, 38);
        private readonly Color BorderLight = Color.FromArgb(229, 231, 235);

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtContact;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        private Panel leftPanel;
        private Panel rightPanel;
        private Image leftBgImage;

        public Register()
        {
            InitializeComponent();
            SetupForm();
            BuildUI();
        }

        private void SetupForm()
        {
            Text = "AeroEase - Create Account";
            Size = new Size(1366, 768);
            MinimumSize = new Size(1000, 720);
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SurfaceWhite;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            FormClosed += (s, e) =>
            {
                if (leftBgImage != null)
                {
                    leftBgImage.Dispose();
                    leftBgImage = null;
                }
            };
        }

        private void BuildUI()
        {
            Controls.Clear();

            leftBgImage = LoadImageFile(@"image\1.png");

            leftPanel = CreateLeftBrandPanel();
            rightPanel = CreateRightRegisterPanel();

            Resize += (s, e) => LayoutSplitPanels();
            Controls.AddRange(new Control[] { leftPanel, rightPanel });
            LayoutSplitPanels();
        }

        private void LayoutSplitPanels()
        {
            int halfWidth = ClientSize.Width / 2;
            leftPanel.SetBounds(0, 0, halfWidth, ClientSize.Height);
            rightPanel.SetBounds(halfWidth, 0, ClientSize.Width - halfWidth, ClientSize.Height);
            leftPanel.Invalidate();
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

        private Panel CreateLeftBrandPanel()
        {
            Panel panel = new Panel { BackColor = LeftPanelBg };

            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                if (leftBgImage != null)
                {
                    Rectangle coverRect = GetCoverRectangle(leftBgImage.Size, panel.ClientRectangle);
                    e.Graphics.DrawImage(leftBgImage, coverRect);

                    using (LinearGradientBrush overlay = new LinearGradientBrush(
                        panel.ClientRectangle,
                        Color.FromArgb(205, 22, 34, 52),
                        Color.FromArgb(155, 30, 46, 68),
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillRectangle(overlay, panel.ClientRectangle);
                    }
                }
                else
                {
                    using (SolidBrush solid = new SolidBrush(LeftPanelBg))
                    {
                        e.Graphics.FillRectangle(solid, panel.ClientRectangle);
                    }
                }
            };

            Label logoBadge = new Label
            {
                Text = "✈",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 68, 98),
                Size = new Size(34, 34),
                Location = new Point(44, 36),
                TextAlign = ContentAlignment.MiddleCenter
            };
            MakeRounded(logoBadge, 8);

            Label brandTitle = new Label
            {
                Text = "AeroEase",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(86, 32)
            };

            Label brandTagline = new Label
            {
                Text = "YOUR JOURNEY, REDEFINED",
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 192, 208),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(87, 54)
            };

            Label eyebrow = new Label
            {
                Text = "JOIN AEROEASE",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = AccentGold,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(46, 235)
            };

            Label headline = new Label
            {
                Text = "Make every journey\r\ncount.",
                Font = new Font("Segoe UI", 30F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(44, 262)
            };

            Label subcopy = new Label
            {
                Text = "Create your customer account and start planning\r\nyour next trip.",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(215, 224, 235),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(46, 375)
            };

            Label footer = new Label
            {
                Text = "Your journey. Your destination. Your AeroEase.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(175, 188, 204),
                BackColor = Color.Transparent,
                AutoSize = true
            };

            panel.Resize += (s, e) => footer.Location = new Point(46, Math.Max(450, panel.Height - 45));

            panel.Controls.AddRange(new Control[]
            {
                logoBadge, brandTitle, brandTagline,
                eyebrow, headline, subcopy, footer
            });
            footer.Location = new Point(46, Math.Max(450, panel.Height - 45));
            return panel;
        }

        private Panel CreateRightRegisterPanel()
        {
            Panel panel = new Panel
            {
                BackColor = SurfaceWhite,
                AutoScroll = true
            };

            const int colWidth = 225;
            const int gap = 16;
            const int totalWidth = (colWidth * 2) + gap;

            Panel formContainer = new Panel
            {
                Size = new Size(totalWidth, 560),
                BackColor = SurfaceWhite
            };

            Label eyebrow = new Label
            {
                Text = "GET STARTED",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = AccentGold,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            Label title = new Label
            {
                Text = "Create account",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(0, 22)
            };

            Label subtitle = new Label
            {
                Text = "Complete the form to register.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(0, 62)
            };

            AddField(formContainer, "FIRST NAME", 0, 98, colWidth, false, out txtFirstName);
            AddField(formContainer, "LAST NAME", colWidth + gap, 98, colWidth, false, out txtLastName);
            AddField(formContainer, "USERNAME", 0, 166, colWidth, false, out txtUsername);
            AddField(formContainer, "EMAIL", colWidth + gap, 166, colWidth, false, out txtEmail);
            AddField(formContainer, "CONTACT NUMBER", 0, 234, colWidth, false, out txtContact);
            AddField(formContainer, "PASSWORD", colWidth + gap, 234, colWidth, true, out txtPassword);
            AddField(formContainer, "CONFIRM PASSWORD", 0, 302, totalWidth, true, out txtConfirmPassword);

            Button btnCreate = new Button
            {
                Text = "Create Account  →",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(totalWidth, 42),
                Location = new Point(0, 382),
                Cursor = Cursors.Hand
            };
            btnCreate.FlatAppearance.BorderSize = 0;
            MakeRounded(btnCreate, 8);
            btnCreate.Click += BtnCreate_Click;

            LinkLabel lnkLogin = new LinkLabel
            {
                Text = "Already registered? Login",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                LinkBehavior = LinkBehavior.HoverUnderline,
                LinkColor = TextMuted,
                ActiveLinkColor = AccentGold,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lnkLogin.Click += (s, e) => OpenLogin();

            LinkLabel lnkHome = new LinkLabel
            {
                Text = "Back to homepage",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                LinkBehavior = LinkBehavior.NeverUnderline,
                LinkColor = TextDark,
                ActiveLinkColor = AccentGold,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lnkHome.Click += (s, e) =>
            {
                Home homeForm = new Home();
                homeForm.FormClosed += (sender2, args) => Close();
                homeForm.Show();
                Hide();
            };

            formContainer.Controls.AddRange(new Control[]
            {
                eyebrow, title, subtitle, btnCreate, lnkLogin, lnkHome
            });
            lnkLogin.Location = new Point((formContainer.Width - lnkLogin.PreferredWidth) / 2, 438);
            lnkHome.Location = new Point((formContainer.Width - lnkHome.PreferredWidth) / 2, 466);

            panel.Resize += (s, e) =>
            {
                formContainer.Location = new Point(
                    Math.Max(20, (panel.Width - formContainer.Width) / 2),
                    Math.Max(20, (panel.Height - formContainer.Height) / 2)
                );
            };

            panel.Controls.Add(formContainer);
            formContainer.Location = new Point(
                Math.Max(20, (panel.Width - formContainer.Width) / 2),
                Math.Max(20, (panel.Height - formContainer.Height) / 2)
            );
            return panel;
        }

        private void AddField(Control parent, string labelText, int x, int y, int width, bool isPassword, out TextBox textBox)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(x, y)
            };

            Panel box = new Panel
            {
                Location = new Point(x, y + 18),
                Size = new Size(width, 38),
                BackColor = SurfaceWhite
            };

            textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TextDark,
                UseSystemPasswordChar = isPassword,
                Location = new Point(10, 9),
                Width = width - 20
            };

            box.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(BorderLight, 1.5F))
                {
                    Rectangle r = box.ClientRectangle;
                    r.Width -= 1;
                    r.Height -= 1;
                    e.Graphics.DrawRectangle(pen, r);
                }
            };

            box.Controls.Add(textBox);
            parent.Controls.AddRange(new Control[] { lbl, box });
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill out all required fields.", "AeroEase Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "AeroEase Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Account created for {txtFirstName.Text} {txtLastName.Text}! Please log in to continue.",
                "AeroEase Register",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            OpenLogin();
        }

        private void OpenLogin()
        {
            Login loginForm = new Login();
            loginForm.FormClosed += (s, e) => Close();
            loginForm.Show();
            Hide();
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