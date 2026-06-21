using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace SafeVault.Views.Account
{
    public class Register.cshtml : PageModel
    {
        private readonly ILogger<Register.cshtml> _logger;

        public Register.cshtml(ILogger<Register.cshtml> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}