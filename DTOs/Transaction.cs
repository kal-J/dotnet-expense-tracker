using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace api.DTOs
{
    public record CreateTransactionDto(
        [Required] decimal Amount,
        [Required] string Description,
        [Required] DateTime Date,
        [Required] string Category,
        [Required] string Type, // "Income" or "Expense"
        string? PaymentMethod,
        string? Notes
    );

    public record UpdateTransactionDto(
        decimal Amount,
        string Description,
        DateTime Date,
        string Category,
        string Type,
        string? PaymentMethod,
        string? Notes
    );

    public record TransactionResponseDto(
        int Id,
        decimal Amount,
        string Description,
        DateTime Date,
        string Category,
        string Type,
        string? PaymentMethod,
        string? Notes,
        DateTime CreatedAt
    );
}