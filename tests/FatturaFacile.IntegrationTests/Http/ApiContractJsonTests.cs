// <copyright file="ApiContractJsonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Iam.Impersonation;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Identity.Data;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The names published by the OpenAPI document are the ones the API really uses.</summary>
/// <param name="factory">The application factory.</param>
public sealed class ApiContractJsonTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>The types of the application are described in snake_case.</summary>
    [Fact]
    public void Configure_NamesTheApplicationTypesLikeTheControllers()
    {
        var json = JsonSerializer.SerializeToElement(new ImpersonationGrantDto("t", DateTime.UnixEpoch), Options());

        Assert.Equal(["token", "expires_at"], json.EnumerateObject().Select(p => p.Name));
        Assert.Throws<ArgumentNullException>(() => ApiContractJson.Configure(null!));
    }

    /// <summary>The Identity endpoints keep the names their clients send and read.</summary>
    [Fact]
    public void Configure_KeepsTheNamesOfTheIdentityEndpoints()
    {
        var options = Options();
        var token = JsonSerializer.SerializeToElement(new AccessTokenResponse { AccessToken = "a", ExpiresIn = 1, RefreshToken = "r" }, options);
        var login = JsonSerializer.Deserialize<LoginRequest>("""{"email":"a@b.test","password":"p","twoFactorCode":"123456"}""", options);

        Assert.True(token.TryGetProperty("accessToken", out _));
        Assert.True(token.TryGetProperty("refreshToken", out _));
        Assert.Equal("123456", login?.TwoFactorCode);
    }

    /// <summary>The bearer login over HTTP is not affected by the options of the document.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Login_StillAnswersWithTheIdentityNames()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var tokens = await client.LoginBearerAsync(ApiFactory.AdminEmail);

        Assert.False(string.IsNullOrEmpty(tokens.GetProperty("accessToken").GetString()));
        Assert.False(string.IsNullOrEmpty(tokens.GetProperty("refreshToken").GetString()));
    }

    private static JsonSerializerOptions Options()
    {
        var options = new JsonOptions();
        ApiContractJson.Configure(options);
        return options.SerializerOptions;
    }
}
