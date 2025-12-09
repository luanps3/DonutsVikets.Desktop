// Project.BLL/Services/CategoriaService.cs
using DonutsVikets.DAL.Repositories;
using DonutsVikets.DTOs;
using DonutsVikets.Models;
using DonutsVikets.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace Project.BLL.Services
{
    // Serviço de negócio que cria um DbContext por operação para evitar concorrência
    public class CategoriaService
    {
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=DonutsVikets3Context;Trusted_Connection=True;";

        private DonutsVikets3Context CreateContext()
        {
            var options = new DbContextOptionsBuilder<DonutsVikets3Context>()
                .UseSqlServer(_connectionString)
                .Options;
            return new DonutsVikets3Context(options);
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAllAsync()
        {
            using var context = CreateContext();
            var repo = new CategoriaRepository(context);
            var list = await repo.GetAllAsync();
            var dto = new List<CategoriaDTO>();
            foreach (var c in list)
            {
                dto.Add(EntityToDto(c));
            }
            return dto;
        }

        public async Task<CategoriaDTO?> GetByIdAsync(int id)
        {
            using var context = CreateContext();
            var repo = new CategoriaRepository(context);
            var c = await repo.GetByIdAsync(id);
            return c == null ? null : EntityToDto(c);
        }

        public async Task<(bool success, string message)> CreateAsync(CategoriaDTO dto)
        {
            using var context = CreateContext();
            var repo = new CategoriaRepository(context);

            if (string.IsNullOrWhiteSpace(dto.Nome))
                return (false, "Nome da categoria é obrigatório.");

            var existing = await repo.GetByNomeAsync(dto.Nome);
            if (existing != null)
                return (false, "Já existe uma categoria com esse nome.");

            var categoria = new Categoria
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao
            };

            await repo.AddAsync(categoria);
            return (true, "Categoria criada com sucesso.");
        }

        public async Task<(bool success, string message)> UpdateAsync(CategoriaDTO dto)
        {
            using var context = CreateContext();
            var repo = new CategoriaRepository(context);

            if (!await repo.ExistsAsync(dto.Id))
                return (false, "Categoria não encontrada.");

            var c = await repo.GetByIdAsync(dto.Id);
            if (c == null)
                return (false, "Categoria não encontrada.");

            c.Nome = dto.Nome;
            c.Descricao = dto.Descricao;

            await repo.UpdateAsync(c);
            return (true, "Categoria atualizada com sucesso.");
        }

        public async Task<(bool success, string message)> DeleteAsync(int id)
        {
            using var context = CreateContext();
            var repo = new CategoriaRepository(context);

            if (!await repo.ExistsAsync(id))
                return (false, "Categoria não existe.");

            await repo.DeleteAsync(id);
            return (true, "Categoria removida com sucesso.");
        }

        private CategoriaDTO EntityToDto(Categoria c)
        {
            return new CategoriaDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                Descricao = c.Descricao
            };
        }
    }
}
