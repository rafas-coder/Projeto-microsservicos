using Microsoft.EntityFrameworkCore;
using ProjetoMicrosservicos.ProductApi.Context;

namespace ProjetoMicrosservicos.ProductApi.Models.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    public CategoryRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<IEnumerable<Category>> GetAll()
    {
        return await _applicationDbContext.Categories.ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetCategoriesProducts()
    {
        return await _applicationDbContext.Categories.Include(c => c.Products).ToListAsync();
    }

    public async Task<Category> GetCategoryById(int id)
    {
        return await _applicationDbContext.Categories.Where(c => c.CategoryId == id).FirstOrDefaultAsync();
    }

    public async Task<Category> Create(Category category)
    {
        _applicationDbContext.Categories.Add(category);
        await _applicationDbContext.SaveChangesAsync();
        return category;
    }

    public async Task<Category> Update(Category category)
    {
        _applicationDbContext.Entry(category).State = EntityState.Modified;
        await _applicationDbContext.SaveChangesAsync();
        return category;
    }

    public async Task<Category> Delete(int id)
    {
        Category category = await GetCategoryById(id);
        _applicationDbContext.Remove(category);
        await _applicationDbContext.SaveChangesAsync();
        return category;
    }

}
