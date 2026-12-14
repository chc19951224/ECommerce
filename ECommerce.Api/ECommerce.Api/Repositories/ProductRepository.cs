using Dapper;
using ECommerce.Api.Contracts.DTOs.Product;
using ECommerce.Api.Contracts.Request.Product;
using ECommerce.Api.Contracts.Response.Product;
using Microsoft.Data.SqlClient;

namespace ECommerce.Api.Repositories
{
    public class ProductRepository
    {
        private readonly string _connectionString;


        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ECommerceCS") ??
                throw new InvalidOperationException("找不到資料庫連綫字串的設定。");
        }


        /// <summary>
        /// 查詢全部商品
        /// </summary>
        public async Task<IEnumerable<QueryProductResponse>?> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql =
                """
                    SELECT 
                        A.Id,                
                        B.Name                  AS CategoryName,
                        A.Brand,
                        A.Name,
                        A.Description,
                        A.Price,
                        A.Stock,
                        C.ImagePath
                    FROM dbo.Product            AS A
                    LEFT JOIN dbo.Category      AS B
                        ON B.Id = A.CategoryId
                    LEFT JOIN dbo.ProductImage  AS C
                        ON C.ProductId = A.Id
                """;

            var rows = await connection.QueryAsync<QueryProductResponse>(sql);

            var products = rows
                .GroupBy(row => row.Id)
                .Select(
                    group =>
                    {
                        var product = group.First();
                        product.ImagePaths = group.Select(row => row.ImagePath).ToList();

                        return product;
                    }
                )
                .ToList();

            return products;
        }


        /// <summary>
        /// 查詢單個商品
        /// </summary>
        public async Task<QueryProductResponse?> GetByIdAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql =
                """
                    SELECT
                	    A.Id,                
                        B.Name                  AS CategoryName,
                        A.Brand,
                        A.Name,
                        A.Description,
                        A.Price,
                        A.Stock,
                        C.ImagePath
                    FROM dbo.Product            AS A
                    LEFT JOIN dbo.Category      AS B
                	    ON B.Id = A.CategoryId
                    OUTER APPLY
                    (
                	    SELECT 
                		    P.ImagePath
                	    FROM dbo.ProductImage   AS P
                	    WHERE P.ProductId = A.Id
                    ) AS C
                    WHERE A.Id = @Id
                    ORDER BY A.Id
                """;

            // 單個商品可能有多張圖片
            var products = (
                await connection.QueryAsync<QueryProductResponse>(
                    sql,
                    new
                    {
                        Id = productId
                    }
                )
            ).ToList();

            // 找出單個商品
            var product = products.FirstOrDefault();
            if (product is null)
            {
                return null;
            }


            product.ImagePaths = products.Select(row => row.ImagePath).ToList();

            return product;
        }


        /// <summary>
        /// 新增商品
        /// </summary>
        public async Task<int> CreateAsync(CreateProductDto dto)
        {
            // 開啓資料庫
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql1 =
                """
                    INSERT INTO dbo.Product 
                    (
                        CategoryId,
                        Brand,
                        Name,
                        Description,
                        Price,
                        Stock
                    )
                    OUTPUT inserted.Id
                    VALUES
                    (
                        @CategoryId,
                        @Brand,
                        @Name,
                        @Description,
                        @Price,
                        @Stock
                    )
                """;

            const string sql2 =
                """
                    INSERT INTO dbo.ProductImage
                    (
                	    ProductId,
                	    ImagePath
                    )
                    VALUES
                    (
                	    @ProductId,
                	    @ImagePath
                    )
                """;

            // 開啓交易
            using var trans = connection.BeginTransaction();
            try
            {
                // 交易 1
                var productId = await connection.ExecuteScalarAsync<int>(
                    sql1,
                    new
                    {
                        CategoryId = dto.CategoryId,
                        Brand = dto.Brand,
                        Name = dto.Name,
                        Description = dto.Description,
                        Price = dto.Price,
                        Stock = dto.Stock
                    },
                    transaction: trans
                );

                // 交易 2
                foreach (var path in dto.ImagePaths)
                {
                    await connection.ExecuteAsync(
                        sql2,
                        new
                        {
                            ProductId = productId,
                            ImagePath = path
                        },
                        transaction: trans
                    );
                }

                trans.Commit();
                return productId;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
