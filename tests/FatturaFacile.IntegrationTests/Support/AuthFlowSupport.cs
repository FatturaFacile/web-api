// <copyright file="AuthFlowSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the password, e-mail verification, two-factor and session flow tests.
/// </summary>
public static class AuthFlowSupport
{
    public const string TwoFactorBase = "/api/v1/auth/two-factor";

    public const string Sessions = "/api/v1/auth/sessions";

    public const string NewPassword = "Another-Password-2027!";

    public static Task<HttpClient> CreateAgentClientAsync(this ApiFactory factory, string email, string agent)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return CreateAgentClientCoreAsync(factory, email, agent);
    }

    public static Task<HttpStatusCode> LoginStatusAsync(this ApiFactory factory, string email, string password)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return LoginStatusCoreAsync(factory, email, password);
    }

    public static Task<string> SeedResetTokenAsync(this ApiFactory factory, Guid userId, DateTime expiresAt)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var token = OpaqueToken.Generate();
            ctx.Add(new PasswordResetToken(userId, OpaqueToken.Hash(token), expiresAt));
            await ctx.SaveChangesAsync();
            return token;
        });
    }

    public static Task<string> SeedVerificationTokenAsync(this ApiFactory factory, Guid userId, DateTime expiresAt)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var token = OpaqueToken.Generate();
            ctx.Add(new EmailVerificationToken(userId, OpaqueToken.Hash(token), expiresAt));
            await ctx.SaveChangesAsync();
            return token;
        });
    }

    public static Task<SeededAccount> SeedUnverifiedAccountAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"{label}-{Guid.NewGuid().ToString("N")[..8]}@api.test");
            user.EmailConfirmed = false;
            await ctx.SaveChangesAsync();
            return new SeededAccount(user.Id, user.Email!);
        });
    }

    public static Task<Guid> SeedTrustedDeviceAsync(this ApiFactory factory, Guid userId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var device = new TrustedDevice(userId, OpaqueToken.Hash(OpaqueToken.Generate()), DateTime.UtcNow.AddDays(10));
            device.Describe("Test laptop", "203.0.113.9");
            ctx.Add(device);
            await ctx.SaveChangesAsync();
            return device.Id;
        });
    }

    public static Task<TwoFactorEnrolment> EnrolTwoFactorAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return EnrolCoreAsync(client);
    }

    private static async Task<TwoFactorEnrolment> EnrolCoreAsync(HttpClient client)
    {
        using var enable = await client.PostAsJsonAsync(TwoFactorBase + "/enable", new { current_password = TestData.Password });
        Assert.Equal(HttpStatusCode.OK, enable.StatusCode);
        var secret = (await enable.ReadJsonAsync()).GetProperty("data").GetProperty("secret").GetString()!;
        foreach (var offset in new[] { 0, -1, 1 })
        {
            using var confirm = await client.PostAsJsonAsync(TwoFactorBase + "/confirm", new { code = TotpCodes.Current(secret, offset) });
            if (confirm.StatusCode == HttpStatusCode.OK)
            {
                var codes = (await confirm.ReadJsonAsync()).GetProperty("data").GetProperty("recovery_codes");
                return new TwoFactorEnrolment(secret, [.. codes.EnumerateArray().Select(c => c.GetString()!)]);
            }
        }

        throw new InvalidOperationException("The authenticator code was never accepted.");
    }

    private static async Task<HttpClient> CreateAgentClientCoreAsync(ApiFactory factory, string email, string agent)
    {
        var client = factory.CreateHttpsClient(handleCookies: false);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(agent);
        return await client.AuthorizeAsync(email);
    }

    private static async Task<HttpStatusCode> LoginStatusCoreAsync(ApiFactory factory, string email, string password)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        return response.StatusCode;
    }
}
