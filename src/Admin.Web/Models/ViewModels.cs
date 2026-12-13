using System.ComponentModel.DataAnnotations;
using AgriConnect.Shared.Contracts;

namespace AgriConnect.Admin.Web.Models;

public class LoginViewModel
{
    [Required] public string Username { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
}

public class UsersViewModel
{
    public UserRole? Role { get; set; }
    public AccountStatus? Status { get; set; }
    public string? Search { get; set; }
    public PagedResult<UserDto>? Result { get; set; }
    public string? Message { get; set; }
    public string? Error { get; set; }
}

public class TransactionsViewModel
{
    public string? EventType { get; set; }
    public string? Source { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public PagedResult<TransactionDto>? Result { get; set; }
}
