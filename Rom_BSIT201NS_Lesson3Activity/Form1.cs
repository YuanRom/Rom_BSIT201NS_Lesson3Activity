using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Rom_BSIT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbProgram.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbProgram.Items.Add("BS Information Technology");
            cmbProgram.Items.Add("BS Computer Engineering");
            cmbProgram.Items.Add("BS Electrical Engineering");
            cmbProgram.Items.Add("BS Computer Science");
            cmbProgram.Items.Add("BS Mechanical Engineering");
            cmbProgram.Items.Add("BS Industrial Engineering");
        }

        private void txtTotalCreditUnits_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Define Fixed Fees (Adjust these amounts to your school's actual rates)
            double sapFee = 1500.00;
            double ciscoFee = 2500.00;
            double bookletFee = 150.00;
            double miscFee = 3000.00; // Example Miscellaneous fee
            double pricePerUnit = 500.00; // Example price per credit unit
            double comLabFee = 1200.00; // Example Computer Lab fee

            // 2. Calculate Total Units from your txtcredit1-7 fields
            double totalUnits = 0;
            for (int i = 1; i <= 7; i++)
            {
                Control[] found = this.Controls.Find("txtcredit" + i, true);
                if (found.Length > 0 && double.TryParse(found[0].Text, out double unitValue))
                {
                    totalUnits += unitValue;
                }
            }

            // 3. Perform Calculations
            double totalTuition = totalUnits * pricePerUnit;
            double totalOtherFees = comLabFee + sapFee + ciscoFee + bookletFee;
            double totalTuitionAndFees = totalTuition + miscFee + totalOtherFees;

            // 4. Installment Logic (Example: 25% each for Downpayment and 3 installments)
            double installmentAmount = totalTuitionAndFees / 4;

            // 5. Display Results in TextBoxes
            // Fixed values
            txtSAPFee.Text = sapFee.ToString("N2");
            txtCiscoFee.Text = ciscoFee.ToString("N2");
            txtBookletFee.Text = bookletFee.ToString("N2");
            txtComLabFee.Text = comLabFee.ToString("N2");
            txtMiscFee.Text = miscFee.ToString("N2");

            // Computed Totals
            txtTotalCreditUnits.Text = totalUnits.ToString();
            txtTotalTuition.Text = totalTuition.ToString("N2");
            txtTotalOtherFees.Text = totalOtherFees.ToString("N2");
            txtTotalTuitionAndFees.Text = totalTuitionAndFees.ToString("N2");

            // Installment Information
            txtDownpayment.Text = installmentAmount.ToString("N2");
            txt1stInstallment.Text = installmentAmount.ToString("N2");
            txt2ndInstallment.Text = installmentAmount.ToString("N2");
            txt3rdInstallment.Text = installmentAmount.ToString("N2");

            // Grand Total
            txtGrandTotal.Text = totalTuitionAndFees.ToString("N2");
            double total = 0;

            
            double lec1 = 0, lab1 = 0;
            double.TryParse(txtlecun1.Text, out lec1);
            double.TryParse(txtleclab1.Text, out lab1);
            txtcredit1.Text = (lec1 + lab1).ToString();
            total += (lec1 + lab1);

            
            double lec2 = 0, lab2 = 0;
            double.TryParse(txtlecun2.Text, out lec2);
            double.TryParse(txtleclab2.Text, out lab2);
            txtcredit2.Text = (lec2 + lab2).ToString();
            total += (lec2 + lab2);

            
            double lec3 = 0, lab3 = 0;
            double.TryParse(txtlecun3.Text, out lec3);
            double.TryParse(txtleclab3.Text, out lab3);
            txtcredit3.Text = (lec3 + lab3).ToString();
            total += (lec3 + lab3);

            
            double lec4 = 0, lab4 = 0;
            double.TryParse(txtlecun4.Text, out lec4);
            double.TryParse(txtleclab4.Text, out lab4);
            txtcredit4.Text = (lec4 + lab4).ToString();
            total += (lec4 + lab4);

            
            double lec5 = 0, lab5 = 0;
            double.TryParse(txtlecun5.Text, out lec5);
            double.TryParse(txtleclab5.Text, out lab5);
            txtcredit5.Text = (lec5 + lab5).ToString();
            total += (lec5 + lab5);

            
            double lec6 = 0, lab6 = 0;
            double.TryParse(txtlecun6.Text, out lec6);
            double.TryParse(txtleclab6.Text, out lab6);
            txtcredit6.Text = (lec6 + lab6).ToString();
            total += (lec6 + lab6);

            
            double lec7 = 0, lab7 = 0;
            double.TryParse(txtlecun7.Text, out lec7);
            double.TryParse(txtleclab7.Text, out lab7);
            txtcredit7.Text = (lec7 + lab7).ToString();
            total += (lec7 + lab7);

          
            txtTotalCreditUnits.Text = total.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            txtStudentName.Clear();
            txtStudentNo.Clear();

            
            cmbProgram.SelectedIndex = -1;
            cmbYearLevel.SelectedIndex = -1;
            cmbScholar.SelectedIndex = -1;

            
            dtpDateEnrolled.Value = DateTime.Now;
        }

        private void btnclearSched_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 7; i++)
            {
                
                string[] prefixes = { "txtcourse", "txtsection", "txtdesc", "txtlecun", "txtleclab", "txtcredit" };

                foreach (string prefix in prefixes)
                {
                    Control[] found = this.Controls.Find(prefix + i, true);
                    if (found.Length > 0)
                    {
                        found[0].Text = "";
                    }
                }
            }
            txtTotalCreditUnits.Clear();
        }
    }
}
