using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Application.Features.Auth.DTos
{
    public class LoginRequestDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? OTP { get; set; }
    }
}
