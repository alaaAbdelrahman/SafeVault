using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using SafeVaultAPI.Controllers;
using SafeVaultAPI.Data;
using SafeVaultAPI.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;

public static class TestHelper
{
    public static AuthController CreateAuthController()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("SafeVaultTestDb")
            .Options;

        var context = new ApplicationDbContext(options);

        var store = new UserStore<ApplicationUser>(context);
        var userManager = new UserManager<ApplicationUser>(
            store,
            new Mock<IOptions<IdentityOptions>>().Object,
            new PasswordHasher<ApplicationUser>(),
            new IUserValidator<ApplicationUser>[0],
            new IPasswordValidator<ApplicationUser>[0],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new Mock<IServiceProvider>().Object,
            new Mock<ILogger<UserManager<ApplicationUser>>>().Object
        );

        var signInManager = new SignInManager<ApplicationUser>(
            userManager,
            new Mock<IHttpContextAccessor>().Object,
            new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
            new Mock<IOptions<IdentityOptions>>().Object,
            new Mock<ILogger<SignInManager<ApplicationUser>>>().Object,
            new Mock<IAuthenticationSchemeProvider>().Object,
            new Mock<IUserConfirmation<ApplicationUser>>().Object
        );

        var inMemorySettings = new Dictionary<string, string?> {
            {"Jwt:Key", "SuperSecureRandomKey1234567890ABCDEF"},
            {"Jwt:Issuer", "SafeVaultAPI"},
            {"Jwt:Audience", "SafeVaultClient"}
        };
        var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

        return new AuthController(userManager, signInManager, config, context);
    }
}
