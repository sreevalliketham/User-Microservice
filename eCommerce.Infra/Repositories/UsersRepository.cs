using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;

namespace eCommerce.Infrastructure.Repositories;

internal class UsersRepository : IUsersRepository
{
    private readonly DapperDbContext _dbContext;

    public UsersRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserID = Guid.NewGuid();

        string query = @"
            INSERT INTO dbo.Users
            (UserID, Email, PersonName, Gender, Password)
            VALUES
            (@UserID, @Email, @PersonName, @Gender, @Password)";

        int rowCountAffected =
            await _dbContext.DbConnection.ExecuteAsync(query, user);

        return rowCountAffected > 0 ? user : null;
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(
        string? email, string? password)
    {
        string query = @"
            SELECT *
            FROM dbo.Users
            WHERE Email = @Email
              AND Password = @Password";

        return await _dbContext.DbConnection
            .QueryFirstOrDefaultAsync<ApplicationUser>(
                query,
                new { Email = email, Password = password }
            );
    }
    public async Task<ApplicationUser?> GetUserByUserId(
       Guid userId)
    {
        string query = @"
            SELECT *
            FROM dbo.Users
            WHERE UserId = @userId ";

        return await _dbContext.DbConnection
            .QueryFirstOrDefaultAsync<ApplicationUser>(
                query,
                new { UserID = userId }
            );
    } 
}
