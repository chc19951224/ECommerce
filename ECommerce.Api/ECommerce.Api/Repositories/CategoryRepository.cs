using Dapper;
using ECommerce.Api.Contracts.DTOs.Category;
using ECommerce.Api.Contracts.Request;
using ECommerce.Api.Contracts.Response.Category;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ECommerce.Api.Repositories
{
    public class CategoryRepository
    {
        private readonly string _connectionString;


        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ECommerceCS") ??
                throw new InvalidOperationException("找不到資料庫連綫字串的設定。");
        }


        /// <summary>
        /// 查詢全部類別
        /// </summary>
        public async Task<IEnumerable<QueryCategoryResponse>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql =
                """ 
                    SELECT 
                	    A.Id                AS Id,
                	    B.Id                AS ImageId,
                	    A.Name,
                	    A.Description,
                	    B.ImagePath,
                	    A.CreateDatetime    AS CreateTime,
                	    A.UpdateDatetime    AS UpdateTime
                    FROM        dbo.Category AS A
                    LEFT JOIN   dbo.CategoryImage AS B
                	    ON B.Id = A.Id
                """;

            return await connection.QueryAsync<QueryCategoryResponse>(sql);
        }


        /// <summary>
        /// 查詢單個類別
        /// </summary>
        public async Task<int> GetByIdAsync(int categoryId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql =
                """
                    SELECT
                	    Id,
                	    Name,
                	    Description,
                	    CreateDatetime,
                	    UpdateDatetime
                    FROM Category
                    WHERE Id = @Id
                """;

            return await connection.QueryFirstOrDefaultAsync<int>(
                sql,
                new
                {
                    Id = categoryId
                }
            );
        }


        /// <summary>
        /// 新增單個類別
        /// </summary>
        public async Task<int> CreateAsync(CreateCategoryDTO dto)
        {
            // 開啓資料庫
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql1 =
                """
                    INSERT INTO Category 
                    (
                	    Name,
                        Description
                    )
                    OUTPUT inserted.Id
                    VALUES
                    (
                	    @Name,
                        @Description
                    )
                """;

            const string sql2 =
                """
                    INSERT INTO CategoryImage
                    (
                	    CategoryId,
                	    ImagePath
                    )
                    VALUES
                    (
                	    @CategoryId,
                	    @ImagePath
                    )
                """;


            // 開啓交易
            using var transaction = connection.BeginTransaction();

            try
            {
                // 交易 1
                var categoryId = await connection.ExecuteScalarAsync<int>(
                    sql1,
                    new
                    {
                        Name = dto.Name,
                        Description = dto.Description
                    },
                    transaction: transaction
                );

                // 交易 2
                await connection.ExecuteAsync(
                    sql2,
                    new
                    {
                        CategoryId = categoryId,
                        ImagePath = dto.ImagePath
                    },
                    transaction: transaction
                );

                transaction.Commit();
                return categoryId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        /// <summary>
        /// 刪除單個分類
        /// </summary>
        public async Task<int> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql =
                """
                    DELETE FROM Category
                    WHERE Id = @Id
                """;

            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
