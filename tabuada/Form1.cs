using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tabuada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            int v1, v2, resultado;

            v1 = int.Parse(txtValor1.Text);
            v2 = int.Parse(txtValor2.Text);

            if (v1 < 1 || v2 > 100)            
            {
               
                lstTabuada.Items.Add("Digite um valor entre 1 e 100");

            }


            else
            {
                if (v1 > v2)
                {
                    lstTabuada.Items.Add("O primeiro valor deve ser menor que o segundo valor");
                }

                else
                {
                    for (int i = v1; i <= v2; i++)
                    {
                        for (int j = 1; j <= 10; j++)
                        {
                            resultado = i * j;
                            lstTabuada.Items.Add(i + " x " + j + " = " + resultado);
                        }

                        lstTabuada.Items.Add("__________________________________________________");
                    }
                }
            }

         
          
        }

        private void lstTabuada_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstTabuada.Items.Clear();
        }

        private void txtValor1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
