using System;
using System.Windows.Forms;

namespace ElectricCircuitTask
{
    public partial class ElectricCircuitForm : Form
    {
        
        private const double R2 = 8.0;
        private const double R3 = 6.0;
        private const double R4 = 5.0;
        private const double Eps4 = 10.0; 

        public ElectricCircuitForm()
        {
            InitializeComponent();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvResults.ColumnCount = 2;
            dgvResults.Columns[0].Name = "Параметр";
            dgvResults.Columns[1].Name = "Значение";
            dgvResults.Columns[0].Width = 220;
            dgvResults.Columns[1].Width = 150;

            dgvResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvResults.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = txtEps1.Text.Replace('.', ',');
                if (!double.TryParse(inputText, out double eps))
                {
                    MessageBox.Show("Пожалуйста, введите корректное числовое значение для ЭДС (ε).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                lblStatus.Text = "Выполнение расчета...";

                const double Eps4 = 10.0;

                double I4 = (eps + Eps4) / (R3 + R4);

                double I3 = I4;

                double I2 = (I3 * R3 - eps) / R2;

                double I1 = I2;

                double I = I1 - I3;

                double R1 = -I3 * R3 / I1;

                double U1 = I * R1;  
                double U2 = I1 * R2; 
                double U3 = I3 * R3;  

                dgvResults.Rows.Clear();
                dgvResults.Rows.Add("Искомое сопротивление R1", $"{R1:F2} Ом");
                dgvResults.Rows.Add("Общий ток I (источник ε)", $"{I:F3} А");
                dgvResults.Rows.Add("Ток I1 (ветвь R1)", $"{I1:F3} А");
                dgvResults.Rows.Add("Ток I2 (ветвь R2)", $"{I2:F3} А");
                dgvResults.Rows.Add("Ток I3 (ветвь R3)", $"{I3:F3} А");
                dgvResults.Rows.Add("Ток I4 (ветвь R4)", $"{I4:F3} А");
                dgvResults.Rows.Add("Напряжение U1 (на R1)", $"{U1:F2} В");
                dgvResults.Rows.Add("Напряжение U2 (на R2)", $"{U2:F3} В");
                dgvResults.Rows.Add("Напряжение U3 (на R3)", $"{U3:F2} В");

                lblStatus.Text = "Расчет успешно выполнен.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка при расчете.";
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}