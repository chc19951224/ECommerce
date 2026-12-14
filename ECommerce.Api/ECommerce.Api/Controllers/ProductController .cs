using ECommerce.Api.Contracts.DTOs.Product;
using ECommerce.Api.Contracts.Request.Product;
using ECommerce.Api.Contracts.Response.Product;
using ECommerce.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/product")]
public class ProductsController : ControllerBase
{
    private readonly CategoryRepository _categoryRepository;
    private readonly ProductRepository _productsRepository;
    private readonly string _imageStorageRoot;
    private const long MAX_IMAGE_SIZE = 5L * 1024 * 1024;


    public ProductsController(
        IConfiguration configuration,
        CategoryRepository categoryRepository,
        ProductRepository productsRepository)
    {
        _imageStorageRoot = configuration["ImageStorage:RootPath"] ??
            throw new InvalidOperationException("找不到圖片存儲路徑的設定");

        _categoryRepository = categoryRepository;
        _productsRepository = productsRepository;
    }


    /// <summary>
    /// 查詢全部商品
    /// </summary>
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerator<QueryProductResponse>>> GetAll()
    {
        var products = await _productsRepository.GetAllAsync();

        return Ok(products);
    }


    /// <summary>
    /// 查詢單個商品
    /// </summary>
    [HttpGet("{productId:int}")]
    public async Task<ActionResult<QueryProductResponse?>> GetById(int productId)
    {
        var product = await _productsRepository.GetByIdAsync(productId);   

        return Ok(product);
    }


    /// <summary>
    /// 新增單個商品
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] CreateProductRequest request)
    {
        /// 檢查圖片數量
        const int MaxImages = 3;
        if (request.Images is null || request.Images.Count == 0 || request.Images.Count > MaxImages)
        {
            return BadRequest($"請上傳 1 至 {MaxImages} 張商品圖片");
        }

        /// 處理圖片數據
        var imagesToSave = new List<(IFormFile File, string Extension)>();

        foreach (var image in request.Images)
        {
            // 檢查每個圖片大小
            if (image.Length == 0 || image.Length > MAX_IMAGE_SIZE)
            {
                return BadRequest("必須上傳分類圖片，且不得超過 5 MB");
            }

            // 圖片格式
            string? extension = image.ContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/webp" => ".jpg",
                "image/png" => ".png",
                _ => null
            };

            if (extension is null)
            {
                return BadRequest("圖片僅限 png/jpg/webp 的格式");
            }

            imagesToSave.Add((image, extension));
        }

        var folderPath = Path.Combine(_imageStorageRoot, "Product");
        Directory.CreateDirectory(folderPath);

        var createdFiles = new List<string>();
        var imagePaths = new List<string>();

        try
        {
            foreach (var (image, extension) in imagesToSave)
            {
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var fullFilePath = Path.Combine(folderPath, fileName);

                await using (var stream = new FileStream(fullFilePath, FileMode.CreateNew, FileAccess.Write))
                {
                    createdFiles.Add(fullFilePath);
                    await image.CopyToAsync(stream);
                }

                imagePaths.Add($"Product/{fileName}");
            }

            // 模型映射
            var dto = new CreateProductDto
            {
                CategoryId = request.CategoryId,
                Brand = request.Brand,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                ImagePaths = imagePaths
            };

            // 寫入資料庫
            int productId = await _productsRepository.CreateAsync(dto);

            return Ok(
                new CreateProductResponse
                {
                    Id = productId,
                    CategoryId = dto.CategoryId,
                    Brand = dto.Brand,
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    Stock = dto.Stock,
                    ImagePaths = dto.ImagePaths
                }
            );
        }
        catch
        {
            foreach (var path in createdFiles)
            {
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }

            throw;
        }
    }
}