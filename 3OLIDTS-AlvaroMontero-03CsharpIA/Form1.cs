
using System;
using System.Globalization;
using System.Windows.Forms;

namespace _3OLIDTS_AlvaroMontero_03CsharpIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtCelsius_TextChanged(object sender, EventArgs e)
        {
            if (txtCelsius.Focused && double.TryParse(txtCelsius.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double c))
            {
                txtFahrenheit.Text = ((c * 9 / 5) + 32).ToString("F2");
                txtKelvin.Text = (c + 273.15).ToString("F2");
            }
            else if (txtCelsius.Text == "" && txtCelsius.Focused) LimpiarOtros("C");
        }

        private void txtFahrenheit_TextChanged(object sender, EventArgs e)
        {
            if (txtFahrenheit.Focused && double.TryParse(txtFahrenheit.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double f))
            {
                double c = (f - 32) * 5 / 9;
                txtCelsius.Text = c.ToString("F2");
                txtKelvin.Text = (c + 273.15).ToString("F2");
            }
            else if (txtFahrenheit.Text == "" && txtFahrenheit.Focused) LimpiarOtros("F");
        }

        private void txtKelvin_TextChanged(object sender, EventArgs e)
        {
            if (txtKelvin.Focused && double.TryParse(txtKelvin.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double k))
            {
                double c = k - 273.15;
                txtCelsius.Text = c.ToString("F2");
                txtFahrenheit.Text = ((c * 9 / 5) + 32).ToString("F2");
            }
            else if (txtKelvin.Text == "" && txtKelvin.Focused) LimpiarOtros("K");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }

        private void LimpiarOtros(string origen)
        {
            if (origen != "C") txtCelsius.Clear();
            if (origen != "F") txtFahrenheit.Clear();
            if (origen != "K") txtKelvin.Clear();
        }
    }
}

