using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;

namespace OfficerService.Services;

public interface IAuthService
{
    Task<Officer?> ValidateAsync(string email, string password);
}

public class AuthService : IAuthService
{
    private readonly OfficerDbContext _db;
    public AuthService(OfficerDbContext db) => _db = db;

    public async Task<Officer?> ValidateAsync(string email, string password)
    {
        var officer = await _db.Officers.FirstOrDefaultAsync(o => o.Email == email);
        if (officer == null || !BCrypt.Net.BCrypt.Verify(password, officer.PasswordHash)) return null;
        return officer;
    }
}
