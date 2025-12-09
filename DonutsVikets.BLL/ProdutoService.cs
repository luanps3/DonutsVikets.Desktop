using DonutsVikets.DAL.Repositories;
using DonutsVikets.Models;
using DonutsVikets.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace Project.BLL.Services
{
    public class ProdutoService
    {
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=DonutsVikets3Context;Trusted_Connection=True;";

        private DonutsVikets3Context CreateContext()
        {
            var options = new DbContextOptionsBuilder<DonutsVikets3Context>()
                .UseSqlServer(_connectionString)
                .Options;
            return new DonutsVikets3Context(options);
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            using var context = CreateContext();
            var repo = new ProdutoRepository(context);
            return await repo.GetAllAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            using var context = CreateContext();
            var repo = new ProdutoRepository(context);
            return await repo.GetByIdAsync(id);
        }

        public async Task AddAsync(Produto p)
        {
            using var context = CreateContext();
            var repo = new ProdutoRepository(context);
            await repo.AddAsync(p);
        }

        public async Task UpdateAsync(Produto p)
        {
            using var context = CreateContext();
            var repo = new ProdutoRepository(context);
            await repo.UpdateAsync(p);
        }

        public async Task DeleteAsync(int id)
        {
            using var context = CreateContext();
            var repo = new ProdutoRepository(context);
            await repo.DeleteAsync(id);
        }
    }
}
