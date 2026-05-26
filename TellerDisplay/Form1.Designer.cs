namespace TellerDisplay
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            labelAppTitle = new Label();
            labelStatus = new Label();
            labelDisplayId = new Label();
            cardContainer = new Panel();
            cardPanel = new RoundedPanel();
            cardLayout = new TableLayoutPanel();
            labelTitle = new Label();
            labelCustomerNumber = new Label();
            labelTeller = new Label();

            SuspendLayout();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            cardContainer.SuspendLayout();
            cardPanel.SuspendLayout();
            cardLayout.SuspendLayout();

            // 
            // rootLayout
            // 
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.BackColor = Color.FromArgb(243, 243, 243);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 2;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(cardContainer, 0, 1);

            // 
            // headerLayout (dark slate top bar)
            // 
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.BackColor = Color.FromArgb(17, 24, 39);
            headerLayout.Padding = new Padding(28, 0, 28, 0);
            headerLayout.Margin = new Padding(0);
            headerLayout.ColumnCount = 3;
            headerLayout.RowCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Controls.Add(labelAppTitle, 0, 0);
            headerLayout.Controls.Add(labelStatus, 1, 0);
            headerLayout.Controls.Add(labelDisplayId, 2, 0);

            // 
            // labelAppTitle
            // 
            labelAppTitle.Dock = DockStyle.Fill;
            labelAppTitle.Margin = new Padding(0);
            labelAppTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            labelAppTitle.ForeColor = Color.White;
            labelAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            labelAppTitle.Text = "Дуудлагын самбар";
            labelAppTitle.BackColor = Color.Transparent;

            // 
            // labelStatus
            // 
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.Margin = new Padding(0);
            labelStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            labelStatus.ForeColor = Color.FromArgb(156, 163, 175);
            labelStatus.TextAlign = ContentAlignment.MiddleRight;
            labelStatus.Text = "\u25CF  Сервер хайж байна...";
            labelStatus.BackColor = Color.Transparent;
            labelStatus.Padding = new Padding(0, 0, 16, 0);

            // 
            // labelDisplayId
            // 
            labelDisplayId.Dock = DockStyle.Fill;
            labelDisplayId.Margin = new Padding(0);
            labelDisplayId.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelDisplayId.ForeColor = Color.FromArgb(147, 197, 253);
            labelDisplayId.TextAlign = ContentAlignment.MiddleRight;
            labelDisplayId.Text = "САМБАР #1";
            labelDisplayId.BackColor = Color.Transparent;

            // 
            // cardContainer (light area that wraps the rounded card)
            // 
            cardContainer.Dock = DockStyle.Fill;
            cardContainer.BackColor = Color.FromArgb(243, 243, 243);
            cardContainer.Padding = new Padding(48, 40, 48, 48);
            cardContainer.Margin = new Padding(0);
            cardContainer.Controls.Add(cardPanel);

            // 
            // cardPanel (WinUI-style rounded white card)
            // 
            cardPanel.Dock = DockStyle.Fill;
            cardPanel.BackColor = Color.White;
            cardPanel.BorderColor = Color.FromArgb(229, 231, 235);
            cardPanel.CornerRadius = 18;
            cardPanel.Controls.Add(cardLayout);

            // 
            // cardLayout
            // 
            cardLayout.Dock = DockStyle.Fill;
            cardLayout.Padding = new Padding(36, 24, 36, 32);
            cardLayout.BackColor = Color.Transparent;
            cardLayout.ColumnCount = 1;
            cardLayout.RowCount = 3;
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            cardLayout.Controls.Add(labelTitle, 0, 0);
            cardLayout.Controls.Add(labelCustomerNumber, 0, 1);
            cardLayout.Controls.Add(labelTeller, 0, 2);

            // 
            // labelTitle
            // 
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.Margin = new Padding(0);
            labelTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(107, 114, 128);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Text = "ҮЙЛЧЛҮҮЛЭГЧ";
            labelTitle.BackColor = Color.Transparent;

            // 
            // labelCustomerNumber
            // 
            labelCustomerNumber.Dock = DockStyle.Fill;
            labelCustomerNumber.Margin = new Padding(0);
            labelCustomerNumber.Font = new Font("Segoe UI Black", 110F, FontStyle.Bold);
            labelCustomerNumber.ForeColor = Color.FromArgb(17, 24, 39);
            labelCustomerNumber.TextAlign = ContentAlignment.MiddleCenter;
            labelCustomerNumber.UseCompatibleTextRendering = true;
            labelCustomerNumber.Text = "—";
            labelCustomerNumber.BackColor = Color.Transparent;

            // 
            // labelTeller
            // 
            labelTeller.Dock = DockStyle.Fill;
            labelTeller.Margin = new Padding(0);
            labelTeller.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            labelTeller.ForeColor = Color.FromArgb(37, 99, 235);
            labelTeller.TextAlign = ContentAlignment.MiddleCenter;
            labelTeller.Text = "ТЕЛЛЕР —";
            labelTeller.BackColor = Color.Transparent;

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(1100, 720);
            MinimumSize = new Size(720, 560);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            Controls.Add(rootLayout);
            Name = "Form1";
            Text = "Дуудлагын самбар";

            cardLayout.ResumeLayout(false);
            cardPanel.ResumeLayout(false);
            cardContainer.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            rootLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private Label labelAppTitle;
        private Label labelStatus;
        private Label labelDisplayId;
        private Panel cardContainer;
        private RoundedPanel cardPanel;
        private TableLayoutPanel cardLayout;
        private Label labelTitle;
        private Label labelCustomerNumber;
        private Label labelTeller;
    }
}
