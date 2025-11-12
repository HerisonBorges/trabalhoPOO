using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CaixaDeSupermercado.Modelos;
using System.IO;

namespace CaixaDeSupermercado
{
	public partial class TelaProdutos : Form
	{
		Dictionary<int, Produto> produtos = new Dictionary<int, Produto>();
		int proximoId = 1;
		private string caminhoArquivo = "produtos.txt";

		public TelaProdutos()
		{
			InitializeComponent();
		}

		private void btnAdicionar_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtNome.Text) ||
				string.IsNullOrWhiteSpace(txtPreco.Text) ||
				string.IsNullOrWhiteSpace(txtQuantidade.Text))
			{
				MessageBox.Show("Preencha todos os campos antes de adicionar o produto!");
				return;
			}

			string precoBruto = txtPreco.Text.Trim().Replace(",", ".");
			string qtdBruto = txtQuantidade.Text.Trim();

			decimal preco;
			int quantidade;

			bool okPreco = decimal.TryParse(precoBruto,
				System.Globalization.NumberStyles.AllowDecimalPoint,
				System.Globalization.CultureInfo.InvariantCulture,
				out preco);

			bool okQtd = int.TryParse(qtdBruto, out quantidade);

			if (!okPreco)
			{
				MessageBox.Show($"Preço inválido. Valor recebido: '{txtPreco.Text}'.\nUse o formato 10,50 ou 10.50.");
				return;
			}

			if (!okQtd)
			{
				MessageBox.Show($"Quantidade inválida. Valor recebido: '{txtQuantidade.Text}'.\nDigite um número inteiro, como 5.");
				return;
			}

			Produto novo = new Produto(proximoId++, txtNome.Text.Trim(), preco, quantidade);
			produtos.Add(novo.Id, novo);

			AtualizarLista();
			LimparCampos();
			SalvarProdutos(); 

			MessageBox.Show("Produto adicionado com sucesso!");
		}

		private void btnEditar_Click(object sender, EventArgs e)
		{
			if (lstProdutos.SelectedItem == null)
			{
				MessageBox.Show("Selecione um produto na lista para editar.");
				return;
			}

			try
			{
				string itemSelecionado = lstProdutos.SelectedItem.ToString();
				int id = int.Parse(itemSelecionado.Split('-')[0].Trim());

				if (produtos.ContainsKey(id))
				{
					string nome = txtNome.Text.Trim();
					decimal preco = decimal.Parse(txtPreco.Text.Replace(',', '.'),
						System.Globalization.CultureInfo.InvariantCulture);
					int quantidade = int.Parse(txtQuantidade.Text);

					produtos[id].Nome = nome;
					produtos[id].Preco = preco;
					produtos[id].Quantidade = quantidade;

					AtualizarLista();
					LimparCampos();
					SalvarProdutos(); 

					MessageBox.Show("Produto atualizado com sucesso!");
				}
			}
			catch
			{
				MessageBox.Show("Erro ao editar o produto. Verifique os campos.");
			}
		}

		private void btnExcluir_Click(object sender, EventArgs e)
		{
			if (lstProdutos.SelectedItem == null)
			{
				MessageBox.Show("Selecione um produto na lista para excluir.");
				return;
			}

			string itemSelecionado = lstProdutos.SelectedItem.ToString();
			int id = int.Parse(itemSelecionado.Split('-')[0].Trim());

			if (produtos.ContainsKey(id))
			{
				produtos.Remove(id);
				AtualizarLista();
				SalvarProdutos(); 

				MessageBox.Show("Produto excluído com sucesso!");
			}
		}

		private void btnListar_Click(object sender, EventArgs e)
		{
			AtualizarLista();
		}

		private void AtualizarLista()
		{
			lstProdutos.Items.Clear();

			foreach (var p in produtos.Values)
			{
				lstProdutos.Items.Add($"{p.Id} - {p.Nome} - R$ {p.Preco:F2} - Qtde: {p.Quantidade}");
			}
		}

		private void LimparCampos()
		{
			txtNome.Clear();
			txtPreco.Clear();
			txtQuantidade.Clear();
		}

		private void TelaProdutos_Load(object sender, EventArgs e)
		{
			CarregarProdutos(); 
		}

		private void SalvarProdutos()
		{
			try
			{
				using (StreamWriter sw = new StreamWriter(caminhoArquivo))
				{
					foreach (var p in produtos.Values)
					{
						sw.WriteLine($"{p.Id};{p.Nome};{p.Preco};{p.Quantidade}");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao salvar produtos: " + ex.Message);
			}
		}

		private void CarregarProdutos()
		{
			try
			{
				if (File.Exists(caminhoArquivo))
				{
					string[] linhas = File.ReadAllLines(caminhoArquivo);
					produtos.Clear();

					foreach (string linha in linhas)
					{
						string[] partes = linha.Split(';');
						if (partes.Length == 4)
						{
							int id = int.Parse(partes[0]);
							string nome = partes[1];
							decimal preco = decimal.Parse(partes[2],
								System.Globalization.CultureInfo.InvariantCulture);
							int quantidade = int.Parse(partes[3]);

							produtos[id] = new Produto(id, nome, preco, quantidade);

							if (id >= proximoId)
								proximoId = id + 1;
						}
					}
					AtualizarLista();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao carregar produtos: " + ex.Message);
			}
		}
	}
}
