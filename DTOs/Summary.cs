using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace api.DTOs
{
    public record BalanceDto(
        decimal TotalIncome,
        decimal TotalExpenses,
        decimal Balance
    );

    public record CategorySummaryDto(
        string Category,
        decimal Total,
        int Count
    );
}