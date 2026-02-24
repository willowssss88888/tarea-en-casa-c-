using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace casa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            String nombre = textBox1.Text;
            int nit = int.Parse(textBox2.Text);
            int cantidad = int.Parse(textBox3.Text);
            double parcial = 0;
            String pago = comboBox1.SelectedItem.ToString();
            String menu = listBox1.SelectedItem.ToString();

            if(menu.Equals("Tijuana")){

                parcial = 40 * cantidad; 
                
            }else if (menu.Equals("MemPhis")){
                cantidad = 1;
                parcial = 48 * cantidad;

            }else if (menu.Equals("Dodger dog")){
                parcial = 35 * cantidad;

            }else if (menu.Equals("Big Hot Dog")){
                cantidad = 1;
                parcial = 68 * cantidad;
            }

           double  d1 = 0;
            if (parcial> 100 && parcial < 200){
                d1 = parcial * 0.03; 
           
            }else if (parcial >= 200 && parcial < 400){
                d1 = parcial * 0.05;
            
            }else if (parcial >= 400){
                d1 = parcial * 0.07;
            }
            
            double d2 = 0;
            double t= 0;
            if(pago.Equals("Efectivo")){
                d2 = parcial * 0.05;
            
            }else if (pago.Equals("Cheque")){
                d2 = parcial * 0.02;

            } else if (pago.Equals("Tarjeta Credito")){
                t = parcial * 0.03;
            }

           double  d3 = 0;
            if (checkBox1.Checked==true){
                d3 = parcial * 0.03;
            }
            
            double d4 = 0;
            if (cantidad >= 4 && cantidad < 6 && (menu.Equals("Tijuana") || menu.Equals("Dodger dog"))){
                 d4 = parcial * 0.03;
             
            }else if (cantidad >= 6 && cantidad <8 && (menu.Equals("Tijuana") || menu.Equals("Dodger dog"))){
                d4= parcial * 0.05;
             
            }else if (cantidad >= 8 && (menu.Equals("Tijuana") || menu.Equals("Dodger dog"))){
                d4= parcial  * 0.07;
            }

            double total = (parcial - (d1+d2+d3+d4)-t);
            
            listBox2.Items.Add("nombre: " + nombre);
            listBox2.Items.Add("nit: " + nit);
            listBox2.Items.Add("cantidad: " + cantidad);
            listBox2.Items.Add("d1: " + d1);
            listBox2.Items.Add("d2: " + d2);
            listBox2.Items.Add("d3: " + d3);
            listBox2.Items.Add("d4: " + d4);
            listBox2.Items.Add("Recargo Tarjeta: " + t);
            listBox2.Items.Add("total" + total);
            dataGridView1.Rows.Add(nombre, nit, d1, d2,t, d3,d4,cantidad, total);
            
        }
    }
}
