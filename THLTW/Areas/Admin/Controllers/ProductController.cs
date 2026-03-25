using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THLTW.Models;
using THLTW.Repositories;

namespace THLTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
    }
}
