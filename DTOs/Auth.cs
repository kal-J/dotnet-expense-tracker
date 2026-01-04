using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace api.DTOs
{
    public record RegisterDto(
        [Required] string Username,
        [Required][EmailAddress] string Email,
        [Required][MinLength(6)] string Password
    );

    public record LoginDto(
        [Required][EmailAddress] string Email,
        [Required] string Password
    );

    public record AuthResponseDto(
        int UserId,
        string Username,
        string Email,
        string Token
    );
}