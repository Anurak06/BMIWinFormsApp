namespace BMIWinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double weight, height;

            if (!double.TryParse(txtWeight.Text, out weight) ||
                !double.TryParse(txtHeight.Text, out height))
            {
                MessageBox.Show("กรุณากรอกน้ำหนักและส่วนสูงให้ถูกต้อง");
                return;
            }

            height = height / 100.0; // แปลง cm → m

            double bmi = 0;
            string category = "";

            // ตรวจสอบเพศและคำนวณต่างกัน
            if (rbMale.Checked)
            {
                // ✔ สูตรของผู้ชาย
                bmi = weight / (height * height);

                if (bmi < 18.5)
                    category = "ผอม (ชาย)";
                else if (bmi < 24.9)
                    category = "ปกติ (ชาย)";
                else if (bmi < 29.9)
                    category = "น้ำหนักเกิน (ชาย)";
                else
                    category = "อ้วน (ชาย)";
            }
            else if (rbFemale.Checked)
            {
                // ✔ สูตรของผู้หญิง (ตัวอย่างปรับสูตร)
                bmi = 0.95 * (weight / (height * height));

                if (bmi < 18.0)
                    category = "ผอม (หญิง)";
                else if (bmi < 23.9)
                    category = "ปกติ (หญิง)";
                else if (bmi < 28.9)
                    category = "น้ำหนักเกิน (หญิง)";
                else
                    category = "อ้วน (หญิง)";
            }
            else
            {
                MessageBox.Show("กรุณาเลือกเพศ");
                return;
            }

            // แสดงผลใน Label เดียว
            lblResult.Text = $"BMI = {bmi:0.00}\n{category}";
        }
    }
}
