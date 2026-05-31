using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO>> GetAllCategoriesAsync();
        Task<CategoryDTO?> GetCategoryByIdAsync(int id);
        Task<IEnumerable<CategoryDTO>> SearchCategoriesAsync(string name);
        Task CreateCategoryAsync(CategoryDTO categoryDTO);
        Task UpdateCategoryAsync(int id, CategoryDTO categoryDTO);
        Task DeleteCategoryAsync(int id);
    }
}
