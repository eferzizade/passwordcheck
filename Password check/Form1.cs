using System.Text.RegularExpressions;

namespace Password_check
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsValidPassword(string pwd)
        {
            // Minimum 8 simvol
            if (pwd.Length < 8) return false;

            // Böyük hərf
            if (!pwd.Any(char.IsUpper)) return false;

            // Kiçik hərf
            if (!pwd.Any(char.IsLower)) return false;

            // Rəqəm
            if (!pwd.Any(char.IsDigit)) return false;

            // Xüsusi simvol
            if (!Regex.IsMatch(pwd, @"[@#$%!*]")) return false;

            // Qadağan olunmuş ardıcıllıqlar
            string[] forbidden = { "123", "abc", "qwerty" };
            return !forbidden.Any(seq => pwd.ToLower().Contains(seq));
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string pwd = textBox1.Text;

            if (IsValidPassword(pwd))
                MessageBox.Show("Password is valid", "Information");
            else
                MessageBox.Show("Password is invalid", "Information");
        }
    }
}
