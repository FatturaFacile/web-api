// <copyright file="TenantRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TenantRegistrationTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    [Fact]
    public async Task Register_CreatesTheTenantAndTheOwnerAndSendsTheVerificationMessage()
    {
        var email = $"owner-{Guid.NewGuid():N}@api.test";
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync(IamAccessSupport.Register, IamAccessSupport.RegistrationBody(email));
        var token = factory.Mailer.LastToken(email, AuthMailKind.EmailVerification);
        using var verify = await client.GetAtAsync($"/api/v1/auth/verify-email?token={token}");
        using var owner = await factory.CreateBearerClientAsync(email);
        using var profile = await owner.GetAtAsync("/api/v1/auth/profile");
        var tenant = (await profile.ReadJsonAsync()).GetProperty("data").GetProperty("active_tenant");

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("success").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, verify.StatusCode);
        Assert.Equal("owner", tenant.GetProperty("role").GetString());
        Assert.Equal("Analytical Engines SA", tenant.GetProperty("name").GetString());
    }

    [Fact]
    public async Task Register_AnswersTheSameForAnAddressThatIsAlreadyRegistered()
    {
        var world = await factory.SeedIamWorldAsync("reg-dup");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync(IamAccessSupport.Register, IamAccessSupport.RegistrationBody(world.MemberEmail));

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Empty(factory.Mailer.To(world.MemberEmail, AuthMailKind.EmailVerification));
    }

    [Fact]
    public async Task Register_ReportsEveryInvalidField()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync(
            IamAccessSupport.Register,
            new
            {
                first_name = string.Empty,
                email = "not-an-email",
                password = "short",
                password_confirmation = "different",
                country = "FR",
                tax_id = "x",
                terms_accepted = false,
            });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "first_name", "last_name", "email", "password", "company_name", "country", "terms_accepted", "privacy_accepted" })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task Register_RejectsAnInvalidTaxIdentifierAndAWeakPassword()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var email = $"tax-{Guid.NewGuid():N}@api.test";

        using var badTaxId = await client.PostAsJsonAsync(IamAccessSupport.Register, new { first_name = "Ada", last_name = "L", email, password = TestData.Password, password_confirmation = TestData.Password, company_name = "Acme", country = "CH", tax_id = "CHE-111.111.111", terms_accepted = true, privacy_accepted = true });
        using var weak = await client.PostAsJsonAsync(IamAccessSupport.Register, IamAccessSupport.RegistrationBody(email, "weakpassword"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTaxId.StatusCode);
        Assert.True((await badTaxId.ReadJsonAsync()).HasError("tax_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weak.StatusCode);
        Assert.True((await weak.ReadJsonAsync()).HasError("password"));
    }

    [Fact]
    public async Task Register_Repeated_AnswersAlikeAndSendsOneMail()
    {
        // Idempotency keys belong to a signed-in user: a repeated registration is answered alike and does nothing
        var email = $"idem-{Guid.NewGuid():N}@api.test";
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var key = Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(IamAccessSupport.Register, IamAccessSupport.RegistrationBody(email), key);
        using var second = await client.PostIdempotentAsync(IamAccessSupport.Register, IamAccessSupport.RegistrationBody(email), key);

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, second.StatusCode);
        Assert.False(second.Headers.Contains("Idempotent-Replayed"));
        Assert.Single(factory.Mailer.To(email, AuthMailKind.EmailVerification));
    }
}
