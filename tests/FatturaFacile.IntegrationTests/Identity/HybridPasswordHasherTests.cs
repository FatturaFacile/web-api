// <copyright file="HybridPasswordHasherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Identity;

/// <summary>
/// Tests for <see cref="HybridPasswordHasher"/> and transparent Laravel bcrypt-to-PBKDF2 migration.
/// </summary>
/// <param name="factory">The test API factory.</param>
public sealed class HybridPasswordHasherTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HybridPasswordHasher _hasher = new();

    /// <summary>
    /// Verifies that newly hashed passwords use PBKDF2 and validate with <see cref="PasswordVerificationResult.Success"/>.
    /// </summary>
    [Fact]
    public void HashPassword_ProducesPbkdf2Hash_AndVerifiesSuccess()
    {
        var user = new ApplicationUser { Email = "pbkdf2@api.test", UserName = "pbkdf2@api.test" };
        var hash = _hasher.HashPassword(user, "CorrectHorseBatteryStaple!1");

        Assert.False(hash.StartsWith("$2", StringComparison.Ordinal));
        Assert.Equal(PasswordVerificationResult.Success, _hasher.VerifyHashedPassword(user, hash, "CorrectHorseBatteryStaple!1"));
    }

    /// <summary>
    /// Verifies that legacy Laravel "$2y$" bcrypt hashes validate and request a transparent rehash.
    /// </summary>
    [Fact]
    public void VerifyHashedPassword_LegacyLaravel2yHash_ReturnsSuccessRehashNeeded()
    {
        var user = new ApplicationUser { Email = "laravel@api.test", UserName = "laravel@api.test" };
        var bcrypt2b = BCrypt.Net.BCrypt.HashPassword("LegacySecret!2026", workFactor: 10);
        var laravel2y = $"$2y${bcrypt2b.AsSpan(4)}";

        var result = _hasher.VerifyHashedPassword(user, laravel2y, "LegacySecret!2026");

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
    }

    /// <summary>
    /// Verifies that "$2a$" and "$2b$" bcrypt hashes also validate and request a rehash.
    /// </summary>
    /// <param name="prefix">The bcrypt version prefix.</param>
    [Theory]
    [InlineData("$2a$")]
    [InlineData("$2b$")]
    public void VerifyHashedPassword_StandardBcryptHashes_ReturnSuccessRehashNeeded(string prefix)
    {
        var user = new ApplicationUser { Email = "bcrypt@api.test", UserName = "bcrypt@api.test" };
        var generated = BCrypt.Net.BCrypt.HashPassword("StandardBcrypt!1", workFactor: 10);
        var prefixed = $"{prefix}{generated.AsSpan(4)}";

        var result = _hasher.VerifyHashedPassword(user, prefixed, "StandardBcrypt!1");

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
    }

    /// <summary>
    /// Verifies that an incorrect password against a legacy bcrypt hash returns <see cref="PasswordVerificationResult.Failed"/>.
    /// </summary>
    [Fact]
    public void VerifyHashedPassword_LegacyBcryptWrongPassword_ReturnsFailed()
    {
        var user = new ApplicationUser { Email = "wrong@api.test", UserName = "wrong@api.test" };
        var bcrypt2b = BCrypt.Net.BCrypt.HashPassword("RightPassword!1", workFactor: 10);
        var laravel2y = $"$2y${bcrypt2b.AsSpan(4)}";

        var result = _hasher.VerifyHashedPassword(user, laravel2y, "WrongPassword!1");

        Assert.Equal(PasswordVerificationResult.Failed, result);
    }

    /// <summary>
    /// Verifies that malformed bcrypt hashes fail gracefully without throwing.
    /// </summary>
    /// <param name="malformedHash">The malformed hash string.</param>
    [Theory]
    [InlineData("$2y$invalid")]
    [InlineData("$2y$10$short")]
    [InlineData("$2a$99$invalidcost")]
    public void VerifyHashedPassword_MalformedBcryptHash_ReturnsFailed(string malformedHash)
    {
        var user = new ApplicationUser { Email = "bad@api.test", UserName = "bad@api.test" };

        var result = _hasher.VerifyHashedPassword(user, malformedHash, "AnyPassword!1");

        Assert.Equal(PasswordVerificationResult.Failed, result);
    }

    /// <summary>
    /// Verifies that an incorrect password against a PBKDF2 hash returns <see cref="PasswordVerificationResult.Failed"/>.
    /// </summary>
    [Fact]
    public void VerifyHashedPassword_Pbkdf2WrongPassword_ReturnsFailed()
    {
        var user = new ApplicationUser { Email = "pbkdf2-wrong@api.test", UserName = "pbkdf2-wrong@api.test" };
        var hash = _hasher.HashPassword(user, "CorrectPassword!1");

        Assert.Equal(PasswordVerificationResult.Failed, _hasher.VerifyHashedPassword(user, hash, "WrongPassword!1"));
    }

    /// <summary>
    /// Verifies that null password or hash inputs throw <see cref="ArgumentNullException"/>.
    /// </summary>
    [Fact]
    public void HashAndVerify_NullArguments_ThrowArgumentNullException()
    {
        var user = new ApplicationUser { Email = "null@api.test", UserName = "null@api.test" };

        _ = Assert.Throws<ArgumentNullException>(() => _hasher.HashPassword(user, null!));
        _ = Assert.Throws<ArgumentNullException>(() => _hasher.VerifyHashedPassword(user, null!, "pass"));
        _ = Assert.Throws<ArgumentNullException>(() => _hasher.VerifyHashedPassword(user, "hash", null!));
    }

    /// <summary>
    /// Verifies end-to-end that signing in with a legacy "$2y$" hash succeeds and upgrades the stored hash to PBKDF2.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test operation.</returns>
    [Fact]
    public async Task SignIn_WithLegacyLaravelHash_SucceedsAndUpgradesHashToPbkdf2()
    {
        const string email = "legacy-upgrade@api.test";
        const string plainPassword = "LegacyUpgrade!2026";
        var bcrypt2b = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 10);
        var laravel2y = $"$2y${bcrypt2b.AsSpan(4)}";

        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email);
            user.PasswordHash = laravel2y;
            return await ctx.SaveChangesAsync();
        });

        await using var scope = factory.Services.CreateAsyncScope();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<ApplicationUser>>();
        _ = Assert.IsType<HybridPasswordHasher>(hasher);

        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = plainPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var upgradedHash = await factory.InGlobalScopeAsync(ctx =>
            ctx.Users
                .Where(u => u.Email == email)
                .Select(u => u.PasswordHash)
                .SingleAsync());

        Assert.NotNull(upgradedHash);
        Assert.False(upgradedHash.StartsWith("$2y$", StringComparison.Ordinal));
        Assert.False(upgradedHash.StartsWith("$2b$", StringComparison.Ordinal));
    }
}
