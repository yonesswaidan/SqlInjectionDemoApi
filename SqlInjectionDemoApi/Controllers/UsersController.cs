using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace SqlInjectionDemoApi.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly string _cs;

    public UsersController(IConfiguration config)
    {
        _cs = config.GetConnectionString("Db")!;
    }

    [HttpGet("vuln")]
    public async Task<IActionResult> Vuln([FromQuery] string username)
    {
        using var db = new SqlConnection(_cs);

        var sql = $"SELECT Id, Username FROM dbo.Users WHERE Username = '{username}'";

        var rows = await db.QueryAsync(sql);
        return Ok(rows);
    }

    [HttpGet("safe")]
    public async Task<IActionResult> Safe([FromQuery] string username)
    {
        using var db = new SqlConnection(_cs);

        var sql = "SELECT Id, Username FROM dbo.Users WHERE Username = @Username";

        var rows = await db.QueryAsync(sql, new { Username = username });
        return Ok(rows);
    }

    [HttpGet("safe-sp")]
    public async Task<IActionResult> SafeSp([FromQuery] string username)
    {
        using var db = new SqlConnection(_cs);

        var rows = await db.QueryAsync(
            "dbo.GetUserByUsername",
            new { Username = username },
            commandType: CommandType.StoredProcedure);

        return Ok(rows);
    }

    [HttpGet("login-vuln")]
    public async Task<IActionResult> LoginVuln([FromQuery] string username, [FromQuery] string password)
    {
        using var db = new SqlConnection(_cs);

        var sql =
            $"SELECT TOP 1 Id, Username FROM dbo.Users " +
            $"WHERE Username = '{username}' AND PasswordHash = '{password}'";

        var user = await db.QueryFirstOrDefaultAsync(sql);

        return Ok(new
        {
            Authenticated = user != null,
            User = user
        });
    }

    [HttpGet("login-safe")]
    public async Task<IActionResult> LoginSafe([FromQuery] string username, [FromQuery] string password)
    {
        using var db = new SqlConnection(_cs);

        var passwordHashBytes = PasswordHasher.Sha256(password);

        var sql =
            "SELECT TOP 1 Id, Username FROM dbo.Users " +
            "WHERE Username = @Username AND PasswordHashBytes = @PasswordHashBytes";

        var user = await db.QueryFirstOrDefaultAsync(sql, new
        {
            Username = username,
            PasswordHashBytes = passwordHashBytes
        });

        return Ok(new
        {
            Authenticated = user != null,
            User = user
        });
    }


    [HttpGet("login-safe-sp")]
    public async Task<IActionResult> LoginSafeSp([FromQuery] string username, [FromQuery] string password)
    {
        using var db = new SqlConnection(_cs);

        var passwordHashBytes = PasswordHasher.Sha256(password);

        var result = await db.QuerySingleAsync<dynamic>(
            "dbo.LoginUser",
            new
            {
                Username = username,
                PasswordHashBytes = passwordHashBytes
            },
            commandType: CommandType.StoredProcedure
        );

        bool success = ((int)result.Success) == 1;

        return Ok(new
        {
            Authenticated = success
        });
    }

    [HttpGet("login-attempts")]
    public async Task<IActionResult> LoginAttempts()
    {
        using var db = new SqlConnection(_cs);

        var rows = await db.QueryAsync(
            "dbo.GetLoginAttempts",
            commandType: CommandType.StoredProcedure);

        return Ok(rows);
    }

}
