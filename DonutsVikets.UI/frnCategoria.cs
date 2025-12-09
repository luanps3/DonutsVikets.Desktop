using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DonutsVikets.UI
{
    public partial class frnCategoria : Form
    {
        public frnCategoria()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            frmPedidos telaPedidos = new frmPedidos();
            telaPedidos.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            frmUsuarios2 telaUsuarios = new frmUsuarios2();
            telaUsuarios.Show();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            frmProduto frmProduto = new frmProduto();
            frmProduto.Show();
        }
    }
}
