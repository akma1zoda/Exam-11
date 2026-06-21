using Application.Interfaces.Repository;

namespace Infrastructure.Repositories;
using Domain.Entities;
using Infrastructure.Persistense;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task<IQueryable<Category>> GetAllAsync()
    {
        return context.Categories.AsQueryable();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await context.Categories.FindAsync(id);
    }

    public async Task AddAsync(Category category)
    {
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }
}