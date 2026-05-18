namespace ElectricCircuitTask
{
    partial class ElectricCircuitForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ElectricCircuitForm));
            txtEps1 = new TextBox();
            btnCalculate = new Button();
            dgvResults = new DataGridView();
            lblConstants = new Label();
            lblStatus = new Label();
            lblTitle = new Label();
            lblInput = new Label();
            pictureBoxScheme = new PictureBox();
            lblText = new Label();
            btnBack = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxScheme).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            
            txtEps1.Font = new Font("Microsoft Sans Serif", 12F);
            txtEps1.Location = new Point(20, 215);
            txtEps1.Name = "txtEps1";
            txtEps1.Size = new Size(260, 26);
            txtEps1.TabIndex = 3;
            txtEps1.Text = "16";
            
            btnCalculate.BackColor = Color.LightBlue;
            btnCalculate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnCalculate.Location = new Point(20, 255);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(260, 45);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "РАССЧИТАТЬ ЦЕПЬ";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvResults.Font = new Font("Microsoft Sans Serif", 9F);
            dgvResults.Location = new Point(487, 185);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersWidth = 25;
            dgvResults.ScrollBars = ScrollBars.Vertical;
            dgvResults.Size = new Size(393, 482);
            dgvResults.TabIndex = 8;
            
            lblConstants.BorderStyle = BorderStyle.FixedSingle;
            lblConstants.Font = new Font("Microsoft Sans Serif", 9F);
            lblConstants.Location = new Point(20, 55);
            lblConstants.Name = "lblConstants";
            lblConstants.Size = new Size(260, 120);
            lblConstants.TabIndex = 1;
            lblConstants.Text = "R_2 = 8 Ом\r\nR_3 = 6 Ом\r\nR_4 = 5 Ом\r\nε_4 = 10 В";
            
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Font = new Font("Microsoft Sans Serif", 10F);
            lblStatus.Location = new Point(300, 670);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(580, 25);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Ожидание ввода ЭДС ...";
            
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(489, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Расчет токов и сопротивлений (Мост Уитстона)";
            
            lblInput.AutoSize = true;
            lblInput.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            lblInput.Location = new Point(20, 185);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(75, 18);
            lblInput.TabIndex = 2;
            lblInput.Text = "Введите ЭДС:";
            
            pictureBoxScheme.BackColor = Color.White;
            pictureBoxScheme.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxScheme.ImageLocation = "2.png";
            pictureBoxScheme.Location = new Point(20, 306);
            pictureBoxScheme.Name = "pictureBoxScheme";
            pictureBoxScheme.Size = new Size(221, 300);
            pictureBoxScheme.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxScheme.TabIndex = 6;
            pictureBoxScheme.TabStop = false;
            
            lblText.BorderStyle = BorderStyle.FixedSingle;
            lblText.Font = new Font("Microsoft Sans Serif", 9.5F);
            lblText.Location = new Point(300, 55);
            lblText.Name = "lblText";
            lblText.Size = new Size(580, 120);
            lblText.TabIndex = 7;
            lblText.Text = resources.GetString("lblText.Text");
                        btnBack.BackColor = Color.LightGray;
            btnBack.Font = new Font("Microsoft Sans Serif", 10F);
            btnBack.Location = new Point(20, 660);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(260, 35);
            btnBack.TabIndex = 5;
            btnBack.Text = "← Назад в меню";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
           
            pictureBox1.BackColor = Color.White;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.ImageLocation = "1.png";
            pictureBox1.Location = new Point(247, 306);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(223, 300);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            
            ClientSize = new Size(900, 700);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(lblConstants);
            Controls.Add(lblInput);
            Controls.Add(txtEps1);
            Controls.Add(btnCalculate);
            Controls.Add(btnBack);
            Controls.Add(pictureBoxScheme);
            Controls.Add(lblText);
            Controls.Add(dgvResults);
            Controls.Add(lblStatus);
            Font = new Font("Microsoft Sans Serif", 10F);
            MinimumSize = new Size(850, 650);
            Name = "ElectricCircuitForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "";
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxScheme).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtEps1;
        private System.Windows.Forms.Button btnCalculate, btnBack;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Label lblConstants;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.PictureBox pictureBoxScheme;
        private PictureBox pictureBox1;
    }
}