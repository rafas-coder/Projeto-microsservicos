using AutoMapper;
using ProjetoMicrosservicos.ProductApi.DTOs;
using ProjetoMicrosservicos.ProductApi.Models;
using ProjetoMicrosservicos.ProductApi.Models.Repositories;

namespace ProjetoMicrosservicos.ProductApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryDTO>> GetCategories()
    {
        IEnumerable<Category> categoriesEntity = await _categoryRepository.GetAll();
        return _mapper.Map<IEnumerable<CategoryDTO>>(categoriesEntity);
    }

    public async Task<IEnumerable<CategoryDTO>> GetCategoriesProducts()
    {
        IEnumerable<Category> categoriesProductsEntity = await _categoryRepository.GetCategoriesProducts();
        return _mapper.Map<IEnumerable<CategoryDTO>>(categoriesProductsEntity);
    }

    public async Task<CategoryDTO> GetCategoryById(int id)
    {
        Category categoryEntity = await _categoryRepository.GetCategoryById(id);
        return _mapper.Map<CategoryDTO>(categoryEntity);
    }
    public async Task AddCategory(CategoryDTO categoryDTO)
    {
        Category categoryEntity = _mapper.Map<Category>(categoryDTO);
        await _categoryRepository.Create(categoryEntity);
        categoryDTO.CategoryId = categoryEntity.CategoryId;
    }
    public async Task UpdateCategory(CategoryDTO categoryDTO)
    {
        Category categoryEntity = _mapper.Map<Category>(categoryDTO);
        await _categoryRepository.Update(categoryEntity);

    }
    public async Task RemoveCategory(int id)
    {
        Category categoryEntity = await _categoryRepository.GetCategoryById(id);
        await _categoryRepository.Delete(categoryEntity.CategoryId);
    }
}
