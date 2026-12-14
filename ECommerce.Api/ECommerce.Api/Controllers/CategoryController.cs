using ECommerce.Api.Contracts.DTOs.Category;
using ECommerce.Api.Contracts.Request.Category;
using ECommerce.Api.Contracts.Response.Category;
using ECommerce.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly string _imageStorageRoot;
        private const long MAX_IMAGE_SIZE = 5L * 1024 * 1024;


        public CategoryController(IConfiguration configuration, CategoryRepository categoryRepository)
        {
            _imageStorageRoot = configuration["ImageStorage:RootPath"] ??
                throw new InvalidOperationException("未讀取到靜態圖片存儲路徑的設定。");
            _categoryRepository = categoryRepository;
        }


        /// <summary>
        /// 查詢全部分類
        /// </summary>
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerator<QueryCategoryResponse>>> GetAll()
        {
            var listCategory = await _categoryRepository.GetAllAsync();

            return Ok(listCategory);
        }


        /// <summary>
        /// 查詢全部分類
        /// </summary>
        [HttpGet]
        public async Task<int> GetById(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }


        /// <summary>
        /// 新增單個分類
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            // 檢查請求參數值
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("必須輸入分類名稱");
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                return BadRequest("必須輸入分類描述");
            }

            if (request.Image.Length == 0 || request.Image.Length > MAX_IMAGE_SIZE)
            {
                return BadRequest("必須上傳分類圖片，且不得超過 5 MB");
            }


            // 圖片格式
            string? fileExtension = request.Image.ContentType switch
            {
                "image/png" => ".png",
                "image/jpeg" => ".jpg",
                "image/webp" => ".jpg",
                _ => ""
            };

            if (fileExtension is null)
            {
                return BadRequest("圖片僅限 png/jpg/webp 的格式");
            }


            var fileName = $"{Guid.NewGuid():N}{fileExtension}";
            var folderPath = Path.Combine(_imageStorageRoot, "Category");
            var fullFilePath = Path.Combine(folderPath, fileName);

            // 創建存儲路徑
            Directory.CreateDirectory(folderPath);

            // 模型映射
            var dto = new CreateCategoryDTO
            {
                Name = request.Name,
                Description = request.Description,
                Image = request.Image,
                ImagePath = $"Category/{fileName}"
            };

            // 複製實體檔案
            bool fileCreated = false;
            try
            {
                await using (FileStream stream = new(fullFilePath, FileMode.Create, FileAccess.Write))
                {
                    await dto.Image.CopyToAsync(stream);
                    fileCreated = true;
                }

                // 寫入資料庫
                int categoryId = await _categoryRepository.CreateAsync(dto);

                return Ok(
                    new CreateCategoryResponse
                    {
                        Id = categoryId,
                        Name = dto.Name,
                        Description = dto.Description,
                        ImagePath = dto.ImagePath
                    }
                );
            }
            catch
            {
                if (fileCreated && System.IO.File.Exists(fullFilePath))
                {
                    System.IO.File.Delete(fullFilePath);
                }

                throw;
            }
            finally
            {
                fileCreated = false;
            }
        }


        /// <summary>
        /// 刪除單個分類
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _categoryRepository.DeleteAsync(id);

            return Ok(result);
        }
    }
}
