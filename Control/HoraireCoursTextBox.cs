using System.Text.RegularExpressions;

namespace GestionEcoleLes4Colombes.Control
{
    public class HoraireCoursTextBox : TextBox
    {
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            // Allow only digits, colons, dashes, and control characters
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ':' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            // Validate the format
            if (!Regex.IsMatch(this.Text, @"^\d{2}:\d{2} -- \d{2}:\d{2}$"))
            {
                this.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.ForeColor = System.Drawing.Color.Black;
            }
        }
    }
}
