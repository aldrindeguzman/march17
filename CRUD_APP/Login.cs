using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get username and passsword fron the textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("plaese enter username and password");
                return;//stpt login process
            }
            //create database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT (*) FROM users WHERE username = @username and password = @password";
                //create my sql query
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameter to prevent sql injections
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //execute query anf get result number
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // relase comand resoursces
                if (count == 1)
                {
                    MessageBox.Show("login successful");
                    Dashboard dashboard = new Dashboard();
                    this.Hide();
                }
               


            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.Message);
                

                }
             finally
            {
                db.Close(); 
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
