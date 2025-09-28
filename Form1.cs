using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Login_page
{
    public partial class Form1 : Form
    {
        DataSet Ds = new DataSet();

        public Form1()
        {
            InitializeComponent();
            Ds.ReadXml("users.xml");
            
        }

        void visib1()
        {
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            username.Visible = true;
            password.Visible = true;
            email.Visible = true;
            birth_date.Visible = true;
            button1.Visible = true;
            button2.Visible = true;
        }
        
        void novisib1() 
        {     
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            username.Visible = false;
            password.Visible = false;
            email.Visible = false;
            birth_date.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
        }

        void visib2()
        {
            label7.Visible = true;
            label6.Visible = true;
            sign_user_name.Visible = true;
            sign_password.Visible = true;
            button6.Visible = true;
            button7.Visible = true;
        }

        void novisib2()
        {
            label7.Visible =false;
            label6.Visible = false;
            sign_user_name.Visible = false;
            sign_password.Visible = false;
            button6.Visible = false;
            button7.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (username.Text =="" || password.Text =="" || email.Text == "")
            {
                MessageBox.Show("Fill the required fields","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else if (!email.Text.EndsWith("@gmail.com") || email.Text.StartsWith("@gmail.com"))
            {
                MessageBox.Show("Invalid email", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (password.Text.Length < 8)
            {
                MessageBox.Show("Password field require 8 characters or more", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (username.Text.Length < 5)
            {
                MessageBox.Show("Username field require at least 5 characters or more", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (username.Text != "" && password.Text != "" && email.Text != "" &&
                email.Text.EndsWith("@gmail.com") && !email.Text.StartsWith("@gmail.com") &&
                password.Text.Length >= 8 && username.Text.Length >= 5)
            {
                DataRow r = Ds.Tables[0].NewRow();
                r[0] = username.Text;
                r[1] = birth_date.Text;
                r[2] = password.Text;
                r[3] = email.Text;
                Ds.Tables[0].Rows.Add(r);
                Ds.WriteXml("users.xml");
                MessageBox.Show("New account created successfully","Created",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            username.Clear();
            password.Clear();
            email.Clear();
            birth_date.Value = DateTime.Now; 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.BackColor == Color.White)
            {
                this.BackColor =Color.DimGray;
                panel1.BackColor = Color.Black;
                label1.ForeColor = Color.White;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label4.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                label6.ForeColor = Color.White;
                label7.ForeColor = Color.White;
                button3.BackColor = Color.Black;
                button3.ForeColor = Color.White;
                button8.BackColor = Color.Black;
                button8.ForeColor = Color.White;
            }
            else if(button3.BackColor == Color.Black)
            {
                this.BackColor = Color.WhiteSmoke;
                panel1.BackColor = Color.White;
                label1.ForeColor = Color.Black;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label4.ForeColor = Color.Black;
                label5.ForeColor = Color.Black;
                label6.ForeColor = Color.Black;
                label7.ForeColor = Color.Black;
                button3.BackColor = Color.White;
                button3.ForeColor = Color.Black;
                button8.BackColor = Color.White;
                button8.ForeColor = Color.Black;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            visib1();
            label5.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            visib2();
            label5.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
            if (label7.Visible == true)
            {
                label5.Visible = true;
                button4.Visible = true;
                button5.Visible = true;
                novisib2();
            }
            else if (label1.Visible == true)
            {
                label5.Visible = true;
                button4.Visible = true;
                button5.Visible = true;
                novisib1();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (sign_user_name.Text == "" || sign_password.Text == "")
            {
                MessageBox.Show("Fill the required fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            for (int i = 0; i < Ds.Tables[0].Rows.Count - 1; i++)
            {
                if (sign_user_name.Text == Ds.Tables[0].Rows[i]["username"].ToString() &&
                    sign_password.Text == Ds.Tables[0].Rows[i]["password"].ToString())
                {
                    MessageBox.Show("Your account exist", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else if (sign_user_name.Text != Ds.Tables[0].Rows[i]["username"].ToString() &&
                         sign_password.Text != Ds.Tables[0].Rows[i]["password"].ToString())
                {
                    MessageBox.Show("Your account dosen't exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


        }

        private void button6_Click(object sender, EventArgs e)
        {
            sign_password.Clear();
            sign_user_name.Clear();
        }
    }
}
