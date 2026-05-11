using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Dinamik_CheckBox
{
    public partial class Form1 : Form
    {
        List<Name> Adlar = new List<Name>();
        public Form1()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        public void button1_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            for (int i = 1; Convert.ToInt32(textBox1.Text) >= i; i++)
            {
                System.Windows.Forms.CheckBox Yeni = new System.Windows.Forms.CheckBox();

                Yeni.Location = new System.Drawing.Point(3, 3);
                Yeni.Size = new System.Drawing.Size(81, 24);
                Yeni.Text = "kutu: " + i.ToString();
                Yeni.Name = i.ToString();

                flowLayoutPanel1.Controls.Add(Yeni);

                Adlar.Add(new Name
                {
                    Kutu = Yeni
                });
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int KacTaneVar = 0;
            foreach (Name name in Adlar) 
            {
                if(name.Kutu.Checked == true)
                {
                   KacTaneVar++;
                   
                }
            }

            listBox1.Items.Clear();
            listBox1.Items.Add("Seçilen Kutu Sayısı: " + KacTaneVar);
            listBox1.Items.Add("");
            listBox1.Items.Add("SEÇİLENLER: ");

            foreach (Name name in Adlar)
            {
                if (name.Kutu.Checked == true)
                {
                    listBox1.Items.Add(name.Kutu.Text);
                }
            }
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
