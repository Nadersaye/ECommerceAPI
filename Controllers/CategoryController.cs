using CWebApplication.DTO;
using CWebApplication.Models;
using CWebApplication.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById([FromRoute]int id)
        {
            Category? category = await _unitOfWork.Categories.GetByIdWithIncludesAsync(id, c => c.Products);

            if (category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }
            CategoriesWithProductNameListDTO categoriesWithProductName = new CategoriesWithProductNameListDTO
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                ProductNames = category.Products.Select(p => p.Name).ToList()
            };
            return SuccessResponse(categoriesWithProductName,"Category retrieved successfully");
        }
    }
}
