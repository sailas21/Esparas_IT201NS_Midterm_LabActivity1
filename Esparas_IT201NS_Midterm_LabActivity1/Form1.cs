using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esparas_IT201NS_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        private Double basic_netincome = 0.00,
            basic_numhrs = 0.00,
            basic_rate = 0.00,
            hono_netincome = 0.00,
            hono_numhrs = 0.00,
            hono_rate = 0.00,
            other_netincome = 0.00,
            other_numhrs = 0.00,
            other_rate = 0.00;

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && (ctrl == basic_netincomeTxtbox || ctrl == hono_netincomeTxtbox || ctrl == other_netincomeTxtbox || ctrl == net_incomeTxtbox || ctrl == gross_incomeTxtbox || ctrl == total_deducTxtbox))
                {

                    continue; 
                }
                if (ctrl is TextBox && string.IsNullOrWhiteSpace(ctrl.Text))
                {
                    MessageBox.Show("Please fill in all the required fields before calculating.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ctrl.BackColor = Color.LightPink; 
                    return;
                }
                else if (ctrl is TextBox)
                {
                    ctrl.BackColor = SystemColors.Window; 
                }
            }
            try
            {

                sss_loan = Convert.ToDouble(sss_loanTxtbox.Text);
                pagibig_loan = Convert.ToDouble(pagibig_loanTxtbox.Text);
                salary_loan = Convert.ToDouble(sal_loanTxtbox.Text);
                faculty_sav_loan = Convert.ToDouble(FS_loanTxtbox.Text);
                salary_savings = Convert.ToDouble(FSD_depositTxtbox.Text);
                other_deduction = Convert.ToDouble(otherLoanTxtBox.Text);
                //formula to compute the data to be computed
                total_contrib = sss_contrib + pagibig_contrib + philhealth_contrib + tax_contrib;
                total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan +
                salary_savings + other_deduction;
                total_deduction = total_contrib + total_loan;
                //codes for converting numeric data to string and display it inside the textboxes
                total_deducTxtbox.Text = total_deduction.ToString("n");
                netincome = grossincome - total_deduction;
                net_incomeTxtbox.Text = netincome.ToString("n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid numbers and make sure they are not empty." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void Newbtn_Click(object sender, EventArgs e)
        {
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            MNameTxtbox.Clear();
            surTxtbox.Clear();
            civil_statusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();
            basic_netincomeTxtbox.Clear();
            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            hono_netincomeTxtbox.Clear();
            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            other_netincomeTxtbox.Clear();
            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            net_incomeTxtbox.Clear();
            gross_incomeTxtbox.Clear();
            sss_contribTxtbox.Clear();
            pagibig_contribTxtbox.Clear();
            philhealth_contribTxtbox.Clear();
            tax_contribTxtbox.Clear();
            sss_loanTxtbox.Clear();
            pagibig_loanTxtbox.Clear();
            FSD_depositTxtbox.Clear();
            FS_loanTxtbox.Clear();
            sal_loanTxtbox.Clear();
            otherLoanTxtBox.Clear();
            total_deducTxtbox.Clear();
        }
        public bool calculate_income_fields()
        {

            if (string.IsNullOrWhiteSpace(basic_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(basic_rateTxtbox.Text))
            {
                basic_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Basic Pay, Rate per Hour and No. of Hours/Cut off.");
                return false;
            }
            try
            {
                basic_numhrs = Convert.ToDouble(basic_numhrsTxtbox.Text);
                basic_rate = Convert.ToDouble(basic_rateTxtbox.Text);
                basic_netincome = basic_numhrs * basic_rate;
                basic_netincomeTxtbox.Text = basic_netincome.ToString("n");


            }
            catch (Exception ex)
            {
                basic_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Basic Pay, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(hono_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(hono_rateTxtbox.Text))
            {
                hono_netincomeTxtbox.Text = "0.00";
                //MessageBox.Show("Please enter a valid number for Honorarium, Rate per Hour and No. of Hours/Cut off.");
                hono_numhrsTxtbox.Text = "0.00";
                hono_rateTxtbox.Text = "0.00";

            }
            try
            {
                hono_numhrs = Convert.ToDouble(hono_numhrsTxtbox.Text);
                hono_rate = Convert.ToDouble(hono_rateTxtbox.Text);
                hono_netincome = hono_numhrs * hono_rate;
                hono_netincomeTxtbox.Text = hono_netincome.ToString("n");

            }
            catch (Exception ex)
            {
                hono_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Honorarium, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(other_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(other_rateTxtbox.Text))
            {
                other_netincomeTxtbox.Text = "0.00";
                //MessageBox.Show("Please enter a valid number for Other Income, Rate per Hour and No. of Hours/Cut off.");
                other_numhrsTxtbox.Text = "0.00";
                other_rateTxtbox.Text = "0.00";

            }
            try
            {
                other_numhrs = Convert.ToDouble(other_numhrsTxtbox.Text);
                other_rate = Convert.ToDouble(other_rateTxtbox.Text);
                other_netincome = other_numhrs * other_rate;
                other_netincomeTxtbox.Text = other_netincome.ToString("n");
                grossincome = basic_netincome + hono_netincome + other_netincome;
                gross_incomeTxtbox.Text = grossincome.ToString("n");

            }
            catch (Exception ex)
            {
                other_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Other Income, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        public double return_sss_contrib()
        {
            double minmsc = 5000; double maxmsc = 35000;
            double employee_rate = 0.05;

            double msc = Math.Round(grossincome / 500.00) * 500;

            msc = Math.Max(minmsc, Math.Min(maxmsc, msc));
            return msc * employee_rate;
        }
        public double return_philhealth_contrib()
        {
            if (grossincome <= 10000)
            {
                return 500.00;
            }
            else if (grossincome > 10000 && grossincome <= 99999.99)
            {
                double premium = grossincome * 0.05;
                if (premium > 5000.00)
                {
                    return 5000.00;
                }
                else
                {
                    return premium;
                }
            }
            else
            {
                return 5000.00;
            }
        }
        public double return_tax()
        {
            double taxable = grossincome - return_sss_contrib() - 200 - return_philhealth_contrib();
            double yearlyincome = taxable * 12;
            double tax = 0.00;
            if (yearlyincome <= 250000)
            {
                tax = 0.00;
            }
            else if (yearlyincome > 250000 && yearlyincome <= 400000)
            {
                tax = 250000 * 0.15;
            }
            else if (yearlyincome > 400000 && yearlyincome <= 800000)
            {
                tax = 22500 + yearlyincome * 0.20;
            }
            else if (yearlyincome > 800000 && yearlyincome <= 2000000)
            {
                tax = 102500 + yearlyincome * 0.25;
            }
            else if (yearlyincome > 2000000 && yearlyincome <= 8000000)
            {
                tax = 402500 + yearlyincome * 0.30;
            }
            else
            {
                tax = 2202500 + yearlyincome * 0.35;
            }
            return tax / 12;
        }

        private void PrintPayslipbtn_Click(object sender, EventArgs e)
        {

        }

        private void sss_loanTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            MNameTxtbox.Clear();
            surTxtbox.Clear();
            civil_statusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();
            basic_netincomeTxtbox.Clear();
            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            hono_netincomeTxtbox.Clear();
            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            other_netincomeTxtbox.Clear();
            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            net_incomeTxtbox.Clear();
            gross_incomeTxtbox.Clear();
            sss_contribTxtbox.Clear();
            pagibig_contribTxtbox.Clear();
            philhealth_contribTxtbox.Clear();
            tax_contribTxtbox.Clear();
            sss_loanTxtbox.Clear();
            pagibig_loanTxtbox.Clear();
            FSD_depositTxtbox.Clear();
            FS_loanTxtbox.Clear();
            sal_loanTxtbox.Clear();
            otherLoanTxtBox.Clear();
            total_deducTxtbox.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!calculate_income_fields())
            {
                return;
            }
            sss_contrib = return_sss_contrib();
            philhealth_contrib = return_philhealth_contrib();
            pagibig_contrib = 200.00;
            tax_contrib = return_tax();
            philhealth_contribTxtbox.Text = philhealth_contrib.ToString("n");
            pagibig_contribTxtbox.Text = pagibig_contrib.ToString("n");
            sss_contribTxtbox.Text = sss_contrib.ToString("n");

            tax_contribTxtbox.Text = tax_contrib.ToString("n");
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private Double netincome = 0.00,
            grossincome = 0.00,
            sss_contrib = 0.00,
            pagibig_contrib = 0.00,
            philhealth_contrib = 0.00,
            tax_contrib = 0.00;
        private Double sss_loan = 0.00,
            pagibig_loan = 0.00,
            salary_loan = 0.00,
            salary_savings = 0.00,
            faculty_sav_loan = 0.00,
            other_deduction = 0.00,
            total_deduction = 0.00,
            total_contrib = 0.00,
            total_loan = 0.00;

        public Form1()
        {
            InitializeComponent();
        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void sss_contribTxtbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
