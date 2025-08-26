using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prySanchezFeresinSP1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        int intentos = 0;
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if ((txtUsuario.Text == "Administrador" && 
                txtContraseña.Text == "@1a" && 
                cmbModulo.Text == "Adm" || cmbModulo.Text == "COM" || cmbModulo.Text == "VTA")||
                (txtUsuario.Text == "John" && 
                txtContraseña.Text == "*2b" && 
                cmbModulo.Text == "SIST") || 
                (txtUsuario.Text == "Ceci" && 
                txtContraseña.Text == "*@3c" && 
                cmbModulo.Text == "ADM" || cmbModulo.Text == "VTA")||
                (txtUsuario.Text == "God" && 
                txtContraseña.Text == "*@#4d" && 
                cmbModulo.Text == "SIST" || cmbModulo.Text == "ADM" || cmbModulo.Text == "COM" || cmbModulo.Text == "VTA"))
            {
                this.Hide();
                frmInicio f = new frmInicio(); 
                f.Text = txtUsuario.Text;
                f.ShowDialog(); 
                this.Show(); 
            }
            else
            {
                MessageBox.Show("Datos Incorrectos. Acceso Denegado");
                intentos++; 
                if (intentos == 3) 
                { 
                    this.Close();
                }
            }
            
            
        }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtContraseña.Text = "";
            txtUsuario.Text = "";
            cmbModulo.SelectedIndex = -1;
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtContraseña.Enabled = false;
            }
            else
            {
                txtContraseña.Enabled = true;
            }
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "")
            {
                cmbModulo.Enabled = false;
            }
            else
            {
                cmbModulo.Enabled = true;
            }
        }

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.Text == "")
            {
                btnAceptar.Enabled = false;
            }
            else
            {
                btnAceptar.Enabled = true;
            }
        }
    }
}
