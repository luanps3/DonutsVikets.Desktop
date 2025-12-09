using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DonutsVikets.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace DonutsVikets.UI
{
    public partial class frmPedidos : Form
    {
        private int? pedidoSelecionadoId = null;
        private DonutsVikets3Context _context;

        public frmPedidos()
        {
            InitializeComponent();
            SetupDependencies();
            this.Load += async (s, e) => await CarregarPedidosAsync();
        }

        private void SetupDependencies()
        {
            var options = new DbContextOptionsBuilder<DonutsVikets3Context>()
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=DonutsVikets3Context;Trusted_Connection=True;")
                .Options;

            _context = new DonutsVikets3Context(options);
            _context.Database.EnsureCreated();
        }

        private async Task CarregarPedidosAsync()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Usuario)
                .AsNoTracking()
                .Select(p => new
                {
                    p.Id,
                    p.DataPedido,
                    p.Status,
                    Cliente = p.Usuario != null ? p.Usuario.Nome : string.Empty
                })
                .ToListAsync();

            dgPedidos.DataSource = pedidos;

            if (dgPedidos.Columns.Contains("Id")) dgPedidos.Columns["Id"].Visible = false;
            if (dgPedidos.Columns.Contains("DataPedido")) dgPedidos.Columns["DataPedido"].HeaderText = "Data Pedido";
            if (dgPedidos.Columns.Contains("Cliente")) dgPedidos.Columns["Cliente"].HeaderText = "Cliente";
        }

        private void dgPedidos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // opcional: tratar cliques em células específicas
        }

        private void dgPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgPedidos.Rows.Count <= e.RowIndex) return;

            var row = dgPedidos.Rows[e.RowIndex];

            if (dgPedidos.Columns.Contains("Id") && row.Cells["Id"].Value != null)
                pedidoSelecionadoId = Convert.ToInt32(row.Cells["Id"].Value);

            var dataVal = dgPedidos.Columns.Contains("DataPedido") ? row.Cells["DataPedido"].Value : null;
            if (dataVal is DateTime dt)
            {
                txtDataPedido.Value = dt;
            }
            else if (DateTime.TryParse(dataVal?.ToString(), out var parsed))
            {
                txtDataPedido.Value = parsed;
            }

            txtStatus.Text = dgPedidos.Columns.Contains("Status") ? (row.Cells["Status"].Value?.ToString() ?? string.Empty) : string.Empty;
        }
    }
}
