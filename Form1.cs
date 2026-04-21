using System;
using System.Windows.Forms;

namespace LabAssignment07
{
    public partial class Form1 : Form
    {
        double currentValue = 0;
        double previousValue = 0;
        string operation = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // 🔢 NUMBER BUTTONS (0–9)
        private void btnNumber_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (txtDisplay.Text == "0" || isOperationPerformed)
            {
                txtDisplay.Clear();
                isOperationPerformed = false;
            }

            txtDisplay.Text += btn.Text;
        }

        // ➕ OPERATIONS (+ - × ÷)
        private void btnOperation_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            previousValue = double.Parse(txtDisplay.Text);
            operation = btn.Text;
            isOperationPerformed = true;
        }

        // 🟰 EQUALS (=)
        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                currentValue = double.Parse(txtDisplay.Text);

                switch (operation)
                {
                    case "+":
                        txtDisplay.Text = (previousValue + currentValue).ToString();
                        break;

                    case "-":
                        txtDisplay.Text = (previousValue - currentValue).ToString();
                        break;

                    case "×":
                        txtDisplay.Text = (previousValue * currentValue).ToString();
                        break;

                    case "÷":
                        if (currentValue == 0)
                        {
                            MessageBox.Show("Cannot divide by zero!");
                            txtDisplay.Text = "0";
                            return;
                        }
                        txtDisplay.Text = (previousValue / currentValue).ToString();
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Invalid input!");
                txtDisplay.Text = "0";
            }
        }

        // 🧹 CLEAR (C)
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            previousValue = 0;
            currentValue = 0;
            operation = "";
        }

        // ⌫ BACKSPACE
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
            }
        }

        // 🔵 DECIMAL (.)
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }
    }
}