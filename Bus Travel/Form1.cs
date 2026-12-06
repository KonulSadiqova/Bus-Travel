using System;
using System.Windows.Forms;

namespace Bus_Travel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            string[] cities = { "Bakı", "Gəncə", "Sumqayıt", "Mingəçevir", "Lənkəran", "Qəbələ", "Şəki", "İsmayıllı", "Quba", "Naxçıvan" };

            comboBox1.Items.AddRange(cities);
            comboBox2.Items.AddRange(cities);

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fromCity = comboBox1.SelectedItem?.ToString() ?? comboBox1.Text.Trim();
            string toCity = comboBox2.SelectedItem?.ToString() ?? comboBox2.Text.Trim();
            string dateText = maskedTextBox1.Text.Trim();
            string seat = textBox1.Text.Trim();
            string fullName = textBox2.Text.Trim();
            string fin = textBox3.Text.Trim();
            string phone = maskedTextBox2.Text.Trim();
            string email = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(fromCity) || string.IsNullOrEmpty(toCity) ||
                !maskedTextBox1.MaskCompleted || string.IsNullOrEmpty(seat) ||
                string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(fin) ||
                !maskedTextBox2.MaskCompleted || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Zəhmət olmasa bütün məlumatları tam daxil edin!");
                return;
            }

            if (fromCity.Equals(toCity, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Çıxış və təyinat şəhəri eyni ola bilməz!");
                return;
            }

            int ticketNumber = listBox1.Items.Count + 1;
            string ticketInfo = $"{ticketNumber}) {fromCity} -> {toCity} ({dateText}) Yer: {seat} | {fullName} | FİN: {fin} | Tel: {phone} | {email}";

            listBox1.Items.Add(ticketInfo);

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox1.Text = "";
            comboBox2.Text = "";
            maskedTextBox1.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            maskedTextBox2.Clear();
            textBox4.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                RenumberTickets();
            }
            else if (listBox1.Items.Count > 0)
            {
                MessageBox.Show("Silmək üçün siyahıdan bir bilet seçin!");
            }
            else
            {
                MessageBox.Show("Siyahı artıq boşdur!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RenumberTickets()
        {
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                string current = listBox1.Items[i].ToString() ?? "";
                int dotIndex = current.IndexOf(") ");
                if (dotIndex != -1)
                {
                    listBox1.Items[i] = (i + 1) + current.Substring(dotIndex);
                }
            }
        }
    }
}