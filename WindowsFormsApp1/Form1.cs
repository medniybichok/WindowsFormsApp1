using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            var tb = new TextBox { Top = 10, Left = 10 };
            var lb = new ListBox { Top = 40, Left = 10, Height = 80 };
            lb.Items.AddRange(new[] { "sin", "cos", "tg" });
            var res = new TextBox { Top = 130, Left = 10, ReadOnly = true };

            Controls.AddRange(new Control[] { tb, lb, res });

            EventHandler calc = (s, e) =>
            {
                if (double.TryParse(tb.Text, out double x) && lb.SelectedItem != null)
                {
                    string func = lb.SelectedItem.ToString();
                    double result = 0;

                    switch (func)
                    {
                        case "sin":
                            result = Math.Sin(x);
                            break;
                        case "cos":
                            result = Math.Cos(x);
                            break;
                        case "tg":
                            result = Math.Tan(x);
                            break;
                    }

                    res.Text = result.ToString();
                }
            };

            tb.TextChanged += calc;
            lb.SelectedIndexChanged += calc;
        }
    }
}