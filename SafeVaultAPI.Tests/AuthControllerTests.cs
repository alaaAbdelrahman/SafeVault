using Xunit;
using Microsoft.AspNetCore.Mvc;
using SafeVaultAPI.Controllers;
using SafeVaultAPI.Models;
using System.Threading.Tasks;

namespace SafeVaultAPI.Tests
{
    public class AuthControllerTests
    {
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            // For now, imagine we have a helper that sets up AuthController
            _controller = TestHelper.CreateAuthController();
        }

        [Fact] // A single test case
        public async Task Login_InvalidUser_ReturnsUnauthorized()
        {
            var dto = new LoginDto
            {
                Email = "nouser@safevault.com",
                Password = "WrongPass!"
            };

            var result = await _controller.Login(dto);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}
