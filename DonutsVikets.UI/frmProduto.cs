using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DonutsVikets.Models;
using Project.BLL.Services;

namespace DonutsVikets.UI
{
    public partial class frmProduto : Form
    {
        CategoriaService categoriaBLL = new CategoriaService();
        ProdutoService produtoBLL = new ProdutoService();
        private int? produtoSelecionadoId = null;

        public frmProduto()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            // Atualizar produto selecionado
            if (produtoSelecionadoId == null)
            {
                MessageBox.Show("Nenhum produto selecionado para atualizar.");
                return;
            }

            if (!decimal.TryParse(txtPreco.Text, out var preco))
            {
                MessageBox.Show("Preço inválido.");
                return;
            }

            if (cboCategoria.SelectedIndex < 0 || cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecione uma categoria válida.");
                return;
            }

            var produto = new Produto()
            {
                Id = produtoSelecionadoId.Value,
                Nome = txtNome.Text,
                Descricao = txtDescricao.Text,
                Preco = preco,
                CategoriaId = Convert.ToInt32(cboCategoria.SelectedValue),
                ImagemUrl = string.Empty
            };

            try
            {
                await produtoBLL.UpdateAsync(produto);
                MessageBox.Show($"Produto {produto.Nome} atualizado com sucesso!");
                await CarregarProdutosAsync();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar produto: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPreco.Text, out var preco))
            {
                MessageBox.Show("Preço inválido.");
                return;
            }

            if (cboCategoria.SelectedIndex < 0 || cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecione uma categoria antes de cadastrar o produto.");
                return;
            }

            var produto = new Produto()
            {
                Nome = txtNome.Text,
                Descricao = txtDescricao.Text,
                Preco = preco,
                CategoriaId = Convert.ToInt32(cboCategoria.SelectedValue),
                ImagemUrl = string.Empty
            };

            try
            {
                await produtoBLL.AddAsync(produto);
                MessageBox.Show($"Produto {produto.Nome} cadastrado com sucesso!");
                await CarregarProdutosAsync();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar produto: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (produtoSelecionadoId == null)
            {
                MessageBox.Show("Nenhum produto selecionado para excluir.");
                return;
            }

            var confirm = MessageBox.Show("Deseja realmente excluir este produto?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await produtoBLL.DeleteAsync(produtoSelecionadoId.Value);
                MessageBox.Show("Produto excluído com sucesso.");
                await CarregarProdutosAsync();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir produto: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        private void txtPreco_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCategoria_TextChanged(object sender, EventArgs e)
        {

        }

        private void LimparCampos()
        {
            txtNome.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            txtPreco.Text = string.Empty;
            cboCategoria.SelectedIndex = -1;
            produtoSelecionadoId = null;
        }

        private async void frmProduto_Load(object sender, EventArgs e)
        {
            try
            {
                var categorias = await categoriaBLL.GetAllAsync();
                var lista = categorias?.ToList() ?? new System.Collections.Generic.List<DonutsVikets.DTOs.CategoriaDTO>();

                cboCategoria.DataSource = lista;
                cboCategoria.DisplayMember = "Nome";
                cboCategoria.ValueMember = "Id";

                cboCategoria.SelectedIndex = -1;
                cboCategoria.Text = "Selecione o tipo";

                await CarregarProdutosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar categorias: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        private async Task CarregarProdutosAsync()
        {
            var produtos = await produtoBLL.GetAllAsync();
            var list = produtos.Select(p => new
            {
                p.Id,
                p.Nome,
                p.Descricao,
                p.Preco,
                Categoria = p.categoria != null ? p.categoria.Nome : string.Empty
            }).ToList();

            // força refresh do DataSource
            guna2DataGridView1.DataSource = null;
            guna2DataGridView1.DataSource = list;

            if (guna2DataGridView1.Columns.Contains("Id")) guna2DataGridView1.Columns["Id"].Visible = false;
            if (guna2DataGridView1.Columns.Contains("Preco")) guna2DataGridView1.Columns["Preco"].DefaultCellStyle.Format = "C2";
            if (guna2DataGridView1.Columns.Contains("Categoria")) guna2DataGridView1.Columns["Categoria"].HeaderText = "Categoria";
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || guna2DataGridView1.Rows.Count <= e.RowIndex) return;

            var row = guna2DataGridView1.Rows[e.RowIndex];

            if (row.Cells["Id"].Value != null)
                produtoSelecionadoId = Convert.ToInt32(row.Cells["Id"].Value);

            txtNome.Text = row.Cells["Nome"].Value?.ToString() ?? string.Empty;
            txtDescricao.Text = row.Cells["Descricao"].Value?.ToString() ?? string.Empty;
            txtPreco.Text = row.Cells["Preco"].Value?.ToString() ?? string.Empty;
            var cat = row.Cells["Categoria"].Value?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(cat))
            {
                for (int i = 0; i < cboCategoria.Items.Count; i++)
                {
                    var item = cboCategoria.Items[i];
                    var val = cboCategoria.GetItemText(item);
                    if (val == cat)
                    {
                        cboCategoria.SelectedIndex = i;
                        break;
                    }
                }
            }
        }
    }
}    