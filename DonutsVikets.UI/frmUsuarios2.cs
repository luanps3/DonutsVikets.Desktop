using DonutsVikets.DAL.Data;
using DonutsVikets.DAL.Repositories;
using DonutsVikets.DTOs;
using Microsoft.EntityFrameworkCore;
using Project.BLL.Services;
using System.Data;

namespace DonutsVikets.UI
{
    public partial class frmUsuarios2 : Form
    {
        private DonutsVikets3Context _context;
        private UsuarioRepository _usuarioRepo;
        private UsuarioService _usuarioService;

        public frmUsuarios2()
        {
            InitializeComponent();
            SetupDependencies();
        }

        private void SetupDependencies()
        {
            var options = new DbContextOptionsBuilder<DonutsVikets3Context>()
                .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=DonutsVikets3Context;Trusted_Connection=True;")
                .Options;

            _context = new DonutsVikets3Context(options);
            try
            {
                _context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao conectar ao banco LocalDB MSSQLLocalDB. Verifique se a instância existe (sqllocaldb info) e está iniciada.\nDetalhes: {ex.Message}", "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _usuarioRepo = new UsuarioRepository(_context);
            _usuarioService = new UsuarioService(_usuarioRepo);
        }

        private async void frmUsuarios2_Load(object sender, EventArgs e)
        {
            await CarregarTiposUsuarioAsync();
            await CarregarUsuariosAsync();
        }

        private async Task CarregarTiposUsuarioAsync()
        {
            var tipos = await _context.TipoUsuarios.AsNoTracking().ToListAsync();
            cmbTipoUsuario.DataSource = tipos;
            cmbTipoUsuario.DisplayMember = "Nome";
            cmbTipoUsuario.ValueMember = "Id";
        }

        private async Task CarregarUsuariosAsync()
        {
            var usuarios = await _usuarioService.GetAllAsync();
            var list = usuarios.Select(u => new
            {
                u.Id,
                u.Nome,
                u.Email,
                Tipo = u.TipoUsuarioNome
            }).ToList();

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = list;

            if (dgvUsuarios.Columns.Contains("Id")) dgvUsuarios.Columns["Id"].Visible = false;
            if (dgvUsuarios.Columns.Contains("Nome")) dgvUsuarios.Columns["Nome"].HeaderText = "Nome";
            if (dgvUsuarios.Columns.Contains("Email")) dgvUsuarios.Columns["Email"].HeaderText = "Email";
            if (dgvUsuarios.Columns.Contains("Tipo")) dgvUsuarios.Columns["Tipo"].HeaderText = "Tipo de Usuário";
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UsuarioDTO
                {
                    Nome = txtNome1.Text,
                    Email = txtEmail1.Text,
                    Senha = txtSenha1.Text,
                    TipoUsuarioId = (int)cmbTipoUsuario.SelectedValue
                };

                var (success, message) = await _usuarioService.CreateAsync(dto);

                if (success)
                {
                    MessageBox.Show($"Usuário {dto.Nome} cadastrado com sucesso!");
                    txtNome1.Text = string.Empty;
                    txtEmail1.Text = string.Empty;
                    txtSenha1.Text = string.Empty;
                    cmbTipoUsuario.SelectedIndex = -1;
                    await CarregarUsuariosAsync();
                }
                else
                {
                    MessageBox.Show($"Erro: {message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado: {ex.Message}");
            }
        }

    }
}
