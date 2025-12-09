using DonutsVikets.DAL.Data;
using DonutsVikets.Models;
using Microsoft.EntityFrameworkCore;

namespace DonutsVikets.DAL.Repositories
{
    public class ProdutoRepository
    {
        private readonly DonutsVikets3Context _context;

        public ProdutoRepository(DonutsVikets3Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            return await _context.Produtos
                .Include(p => p.categoria)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .Include(p => p.categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Produto produto)
        {
            // Atualiza a entidade existente para evitar problemas com entidades desconectadas
            var ent = await _context.Produtos.FindAsync(produto.Id);
            if (ent == null)
                throw new InvalidOperationException("Produto não encontrado para atualização.");

            ent.Nome = produto.Nome;
            ent.Descricao = produto.Descricao;
            ent.Preco = produto.Preco;
            ent.CategoriaId = produto.CategoriaId;

            // Não sobrescrever a navegação 'categoria' aqui — EF ajustará com base em CategoriaId
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ent = await _context.Produtos.FindAsync(id);
            if (ent != null)
            {
                _context.Produtos.Remove(ent);
                await _context.SaveChangesAsync();
            }
        }
    }
}
