using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaixaDeSupermercado
{
	public partial class TelaPrincipal : Form
	{
		public TelaPrincipal()
		{
			InitializeComponent();
		}

		private void btnProdutos_Click(object sender, EventArgs e)
		{
			TelaProdutos telaProdutos = new TelaProdutos();
			telaProdutos.ShowDialog(); 
		}
	}
}
