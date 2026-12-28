// <copyright file="HumanResourcesCareersPageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public careers page and the stage switches of the recruiting settings over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesCareersPageTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Careers = "/api/v1/public/careers";
    private const string Templates = "/api/v1/hr/recruiting/email-templates";

    /// <summary>The page shows the company name, the texts in the language asked for and the languages written, without sign-in.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Page_ShowsTheTextsOfTheCompany_WithoutSignIn()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareers");
        var slug = "acme-" + Guid.NewGuid().ToString("N")[..8];
        var name = await SeedSettingsAsync(world.Tenant, new RecruitingCareersSettings
        {
            CareersSlug = slug,
            CareersEnabled = true,
            Intro = /*lang=json,strict*/ """{"en":"Join us","it-CH":"Unisciti a noi","de-CH":""}""",
            PrivacyNotice = /*lang=json,strict*/ """{"en":"Privacy","fr-CH":7}""",
            PrivacyPolicyUrl = "https://example.test/privacy",
            ConsentTextVersion = "v2",
            RetentionDefaultMonths = 9,
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var plain = await anonymous.GetAtAsync($"{Careers}/{slug}");
        using var italian = await anonymous.GetAtAsync($"{Careers}/{slug}?locale=it-CH");
        using var unknownLocale = await anonymous.GetAtAsync($"{Careers}/{slug.ToUpperInvariant()}?locale=xx");
        var plainData = (await plain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal(name, plainData.GetProperty("company_name").GetString());
        Assert.Equal("Join us", plainData.GetProperty("intro").GetString());
        Assert.Equal("Privacy", plainData.GetProperty("privacy_notice").GetString());
        Assert.Equal("https://example.test/privacy", plainData.GetProperty("privacy_policy_url").GetString());
        Assert.Equal("v2", plainData.GetProperty("consent_text_version").GetString());
        Assert.Equal(9, plainData.GetProperty("retention_months").GetInt32());
        Assert.Equal(["it-CH", "en"], plainData.GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
        var italianData = (await italian.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Unisciti a noi", italianData.GetProperty("intro").GetString());
        Assert.Equal("Privacy", italianData.GetProperty("privacy_notice").GetString());
        var fallbackData = (await unknownLocale.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, unknownLocale.StatusCode);
        Assert.Equal("Join us", fallbackData.GetProperty("intro").GetString());
    }

    /// <summary>A written company name wins over the name of the company, and a page without texts offers English only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Page_UsesTheWrittenCompanyName_AndFallsBackToTheFirstText()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersName");
        var slug = "named-" + Guid.NewGuid().ToString("N")[..8];
        _ = await SeedSettingsAsync(world.Tenant, new RecruitingCareersSettings
        {
            CareersSlug = slug,
            CareersEnabled = true,
            CompanyName = "  Acme Careers  ",
            PrivacyNotice = /*lang=json,strict*/ """{"de-CH":"Datenschutz"}""",
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Careers}/{slug}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Acme Careers", data.GetProperty("company_name").GetString());
        Assert.Equal(string.Empty, data.GetProperty("intro").GetString());
        Assert.Equal("Datenschutz", data.GetProperty("privacy_notice").GetString());
        Assert.Equal(["en"], data.GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("v1", data.GetProperty("consent_text_version").GetString());
        Assert.Equal(6, data.GetProperty("retention_months").GetInt32());
    }

    /// <summary>Unknown, switched-off and suspended pages and broken texts answer 404 or show nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Page_IsNotFound_ForUnknownDisabledOrSuspendedCompanies()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersHidden");
        var off = "off-" + Guid.NewGuid().ToString("N")[..8];
        var broken = "broken-" + Guid.NewGuid().ToString("N")[..8];
        var suspended = "suspended-" + Guid.NewGuid().ToString("N")[..8];
        _ = await SeedSettingsAsync(world.Tenant, new RecruitingCareersSettings { CareersSlug = off, CareersEnabled = false });
        var other = await factory.InGlobalScopeAsync(async db =>
        {
            var tenant = await TestData.AddTenantAsync(db, "Suspended " + suspended);
            tenant.Suspend();
            var settings = new RecruitingCareersSettings { CareersSlug = suspended, CareersEnabled = true };
            settings.AssignTenant(tenant.Id);
            db.Add(settings);
            await db.SaveChangesAsync();
            return tenant.Id;
        });
        _ = await SeedBrokenAsync(world.Foreign, broken);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var unknown = await anonymous.GetAtAsync($"{Careers}/nobody-{Guid.NewGuid():N}");
        using var disabled = await anonymous.GetAtAsync($"{Careers}/{off}");
        using var suspendedPage = await anonymous.GetAtAsync($"{Careers}/{suspended}");
        using var blank = await anonymous.GetAtAsync($"{Careers}/%20");
        using var brokenPage = await anonymous.GetAtAsync($"{Careers}/{broken}");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, disabled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, suspendedPage.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, blank.StatusCode);
        Assert.NotEqual(Guid.Empty, other);
        var brokenData = (await brokenPage.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, brokenPage.StatusCode);
        Assert.Equal(string.Empty, brokenData.GetProperty("intro").GetString());
        Assert.Equal(string.Empty, brokenData.GetProperty("privacy_notice").GetString());
        Assert.Equal(["en"], brokenData.GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
    }

    /// <summary>A stage the company switched off lists its default e-mails as disabled, and a written e-mail keeps its own flag.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EmailTemplates_ShowTheStageSwitchesOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersSwitches");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await SeedSettingsAsync(world.Tenant, new RecruitingCareersSettings
        {
            Pipeline = /*lang=json,strict*/ """{"hr_screening":{"enabled":false},"technical_interview":{"enabled":true},"manager_interview":{"auto_email":false},"offer_extended":"off","applied":{"enabled":false}}""",
        });

        using var screening = await owner.GetAtAsync($"{Templates}?stage=hr_screening&locale=en");
        using var technical = await owner.GetAtAsync($"{Templates}?stage=technical_interview&locale=en");
        using var manager = await owner.GetAtAsync($"{Templates}?stage=manager_interview&locale=en");
        using var offer = await owner.GetAtAsync($"{Templates}?stage=offer_extended&locale=en");
        using var applied = await owner.GetAtAsync($"{Templates}?stage=applied&locale=en");
        Assert.False((await screening.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());
        Assert.True((await technical.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());
        Assert.True((await manager.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());
        Assert.True((await offer.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());
        Assert.True((await applied.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());

        using var saved = await owner.PutAsJsonAsync($"{Templates}/hr_screening/en", new { subject = "Screening", body = "We will call you", is_enabled = true });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        using var written = await owner.GetAtAsync($"{Templates}?stage=hr_screening&locale=en");
        var row = (await written.ReadJsonAsync()).GetProperty("data")[0];
        Assert.True(row.GetProperty("is_enabled").GetBoolean());
        Assert.False(row.GetProperty("is_default").GetBoolean());
        using var otherLocale = await owner.GetAtAsync($"{Templates}?stage=hr_screening&locale=de-CH");
        Assert.False((await otherLocale.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_enabled").GetBoolean());
    }

    private Task<string> SeedSettingsAsync(Guid tenant, RecruitingCareersSettings settings) =>
        factory.InGlobalScopeAsync(async db =>
        {
            settings.AssignTenant(tenant);
            db.Add(settings);
            await db.SaveChangesAsync();
            return (await db.Set<Tenant>().IgnoreQueryFilters().SingleAsync(x => x.Id == tenant)).Name;
        });

    private Task<string> SeedBrokenAsync(Guid tenant, string slug) =>
        SeedSettingsAsync(tenant, new RecruitingCareersSettings { CareersSlug = slug, CareersEnabled = true, Intro = "not json", PrivacyNotice = "[1,2]" });
}
