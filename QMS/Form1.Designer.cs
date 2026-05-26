namespace QMS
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
            contentLayout = new TableLayoutPanel();
            labelInstructions = new Label();
            PrintButton = new Button();
            labelQueueInfo = new Label();

            SuspendLayout();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            contentLayout.SuspendLayout();

            // rootLayout
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.BackColor = Color.FromArgb(243, 243, 243);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 2;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(contentLayout, 0, 1);

            // headerLayout
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.BackColor = Color.FromArgb(17, 24, 39);
            headerLayout.Padding = new Padding(28, 0, 28, 0);
            headerLayout.Margin = new Padding(0);
            headerLayout.ColumnCount = 2;
            headerLayout.RowCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Controls.Add(labelAppTitle, 0, 0);
            headerLayout.Controls.Add(labelStatus, 1, 0);

            // labelAppTitle
            labelAppTitle.Dock = DockStyle.Fill;
            labelAppTitle.Margin = new Padding(0);
            labelAppTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            labelAppTitle.ForeColor = Color.White;
            labelAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            labelAppTitle.Text = "Дугаар авах систем";
            labelAppTitle.BackColor = Color.Transparent;

            // labelStatus
            labelStatus.AutoSize = true;
            labelStatus.Anchor = AnchorStyles.Right;
            labelStatus.Margin = new Padding(0);
            labelStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            labelStatus.ForeColor = Color.FromArgb(156, 163, 175);
            labelStatus.TextAlign = ContentAlignment.MiddleRight;
            labelStatus.Text = "\u25CF  Бэлэн";
            labelStatus.BackColor = Color.Transparent;

            // contentLayout
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.BackColor = Color.FromArgb(243, 243, 243);
            contentLayout.Padding = new Padding(48, 36, 48, 36);
            contentLayout.Margin = new Padding(0);
            contentLayout.ColumnCount = 1;
            contentLayout.RowCount = 3;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            contentLayout.Controls.Add(labelInstructions, 0, 0);
            contentLayout.Controls.Add(PrintButton, 0, 1);
            contentLayout.Controls.Add(labelQueueInfo, 0, 2);

            // labelInstructions
            labelInstructions.Dock = DockStyle.Fill;
            labelInstructions.Margin = new Padding(0, 0, 0, 16);
            labelInstructions.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular);
            labelInstructions.ForeColor = Color.FromArgb(75, 85, 99);
            labelInstructions.TextAlign = ContentAlignment.MiddleCenter;
            labelInstructions.Text = "Үйлчилгээ авахын тулд доорх товчийг дарна уу";
            labelInstructions.BackColor = Color.Transparent;

            // PrintButton
            PrintButton.Dock = DockStyle.Fill;
            PrintButton.Margin = new Padding(0, 0, 0, 16);
            PrintButton.BackColor = Color.FromArgb(37, 99, 235);
            PrintButton.ForeColor = Color.White;
            PrintButton.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold);
            PrintButton.FlatStyle = FlatStyle.Flat;
            PrintButton.FlatAppearance.BorderSize = 0;
            PrintButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            PrintButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            PrintButton.Cursor = Cursors.Hand;
            PrintButton.Text = "Дугаар авах";
            PrintButton.UseVisualStyleBackColor = false;
            PrintButton.Click += PrintButton_Click;

            // labelQueueInfo
            labelQueueInfo.Dock = DockStyle.Fill;
            labelQueueInfo.Margin = new Padding(0);
            labelQueueInfo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            labelQueueInfo.ForeColor = Color.FromArgb(17, 24, 39);
            labelQueueInfo.TextAlign = ContentAlignment.MiddleCenter;
            labelQueueInfo.Text = "Таны өмнө — үйлчлүүлэгч байна";
            labelQueueInfo.BackColor = Color.Transparent;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(900, 560);
            MinimumSize = new Size(640, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(rootLayout);
            Name = "Form1";
            Text = "Дугаар авах";

            contentLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            headerLayout.PerformLayout();
            rootLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private Label labelAppTitle;
        private Label labelStatus;
        private TableLayoutPanel contentLayout;
        private Label labelInstructions;
        private Button PrintButton;
        private Label labelQueueInfo;
    }
}
