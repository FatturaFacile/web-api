// <copyright file="HumanResourcesRecruitingSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The recruiting settings (careers page, retention, pipeline stages) and the job offer signature over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesRecruitingSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/hr/recruiting/settings";
    private const string Offers = "/api/v1/hr/recruiting/offers";
    private const string Careers = "/api/v1/public/careers";

    /// <summary>A company that never saved settings gets the defaults, with the stages in order and every label.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_ShowTheDefaults()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingDefaults");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await owner.GetAtAsync(Settings);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var careers = data.GetProperty("careers");
        Assert.False(careers.GetProperty("enabled").GetBoolean());
        Assert.Equal(JsonValueKind.Null, careers.GetProperty("slug").ValueKind);
        Assert.False(string.IsNullOrEmpty(careers.GetProperty("company_name").GetString()));
        Assert.Equal("v1", careers.GetProperty("consent_text_version").GetString());
        Assert.Empty(careers.GetProperty("intro").EnumerateObject());
        Assert.Equal(6, data.GetProperty("retention").GetProperty("default_months").GetInt32());
        var stages = data.GetProperty("pipeline").GetProperty("stages").EnumerateArray().ToList();
        Assert.Equal(["applied", "hr_screening", "technical_interview", "manager_interview", "offer_extended", "hired", "rejected"], stages.Select(x => x.GetProperty("stage").GetString()));
        Assert.Equal([true, false, true, true, false, false, true], stages.Select(x => x.GetProperty("auto_email").GetBoolean()));
        Assert.All(stages, x => Assert.True(x.GetProperty("enabled").GetBoolean()));
        Assert.Equal("HR screening", stages[1].GetProperty("labels").GetProperty("en").GetString());
        Assert.Equal("Screening HR", stages[1].GetProperty("labels").GetProperty("it-CH").GetString());
        Assert.Equal(5, stages[0].GetProperty("labels").EnumerateObject().Count());
        using var denied = await reader.GetAtAsync(Settings);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>The settings are validated, saved in part and shown again; the careers page follows them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidated_Saved_AndShownAgain()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingSave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var taken = "taken-" + Guid.NewGuid().ToString("N")[..8];
        await SeedForeignSettingsAsync(taken);

        using var invalid = await owner.PutAsJsonAsync(Settings, new
        {
            careers = new
            {
                enabled = "maybe",
                slug = "A",
                company_name = new string('c', 151),
                intro = new Dictionary<string, string> { ["en"] = new string('i', 10_001), ["xx"] = "Hello" },
                privacy_notice = new Dictionary<string, string> { ["de-CH"] = new string('p', 20_001) },
                privacy_policy_url = "ftp://policy.test",
                consent_text_version = (string?)null,
            },
            retention = new { default_months = 7 },
            pipeline = new
            {
                stages = new object[]
                {
                    new { stage = "applied", enabled = false },
                    new { stage = "hired", enabled = false },
                    new { stage = "hr_screening", labels = new Dictionary<string, string> { ["en"] = new string('l', 61), ["xx"] = "No" } },
                    new { stage = "hr_screening" },
                    new { stage = "nowhere" },
                    new { enabled = true },
                },
            },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[]
        {
            "careers.enabled", "careers.slug", "careers.company_name", "careers.intro", "careers.intro.en", "careers.privacy_notice.de-CH", "careers.privacy_policy_url",
            "careers.consent_text_version", "retention.default_months", "pipeline.stages.0.enabled", "pipeline.stages.1.enabled", "pipeline.stages.2.labels",
            "pipeline.stages.2.labels.en", "pipeline.stages.3.stage", "pipeline.stages.4.stage", "pipeline.stages.5.stage",
        })
        {
            Assert.True(errors.HasError(key), key);
        }

        using var duplicate = await owner.PutAsJsonAsync(Settings, new { careers = new { slug = taken } });
        Assert.True((await duplicate.ReadJsonAsync()).HasError("careers.slug"));
        using var shortSlug = await owner.PutAsJsonAsync(Settings, new { careers = new { slug = "ab" } });
        Assert.True((await shortSlug.ReadJsonAsync()).HasError("careers.slug"));
        using var longSlug = await owner.PutAsJsonAsync(Settings, new { careers = new { slug = new string('a', 61) } });
        Assert.True((await longSlug.ReadJsonAsync()).HasError("careers.slug"));
        using var withoutSlug = await owner.PutAsJsonAsync(Settings, new { careers = new { enabled = true } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutSlug.StatusCode);
        Assert.True((await withoutSlug.ReadJsonAsync()).HasError("careers.slug"));
        using var denied = await reader.PutAsJsonAsync(Settings, new { retention = new { default_months = 12 } });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var nothing = await owner.PutAsJsonAsync(Settings, new { });
        Assert.Equal(HttpStatusCode.OK, nothing.StatusCode);
        Assert.Empty(await StoredAsync(world.Tenant, x => x.CareersEnabled));

        var slug = "saved-" + Guid.NewGuid().ToString("N")[..8];
        using var saved = await owner.PutAsJsonAsync(Settings, new
        {
            careers = new
            {
                enabled = true,
                slug,
                company_name = "  Acme Careers ",
                intro = new Dictionary<string, string?> { ["it-CH"] = "Unisciti a noi", ["en"] = "Join us", ["de-CH"] = null },
                privacy_notice = new Dictionary<string, string> { ["en"] = "Privacy" },
                privacy_policy_url = "https://example.test/privacy",
                consent_text_version = "v3",
            },
            retention = new { default_months = 12 },
            pipeline = new
            {
                stages = new object[]
                {
                    new { stage = "hr_screening", enabled = false, auto_email = true, labels = new Dictionary<string, string?> { ["en"] = "Phone screen", ["it-CH"] = " ", ["de-CH"] = null } },
                    new { stage = "applied", auto_email = false },
                },
            },
        });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        var careers = data.GetProperty("careers");
        Assert.True(careers.GetProperty("enabled").GetBoolean());
        Assert.Equal(slug, careers.GetProperty("slug").GetString());
        Assert.Equal("Acme Careers", careers.GetProperty("company_name").GetString());
        Assert.Equal(["it-CH", "en"], careers.GetProperty("intro").EnumerateObject().Select(x => x.Name));
        Assert.Equal("v3", careers.GetProperty("consent_text_version").GetString());
        Assert.Equal(12, data.GetProperty("retention").GetProperty("default_months").GetInt32());
        var stages = data.GetProperty("pipeline").GetProperty("stages").EnumerateArray().ToList();
        Assert.False(stages[0].GetProperty("auto_email").GetBoolean());
        Assert.False(stages[1].GetProperty("enabled").GetBoolean());
        Assert.True(stages[1].GetProperty("auto_email").GetBoolean());
        Assert.Equal("Phone screen", stages[1].GetProperty("labels").GetProperty("en").GetString());
        Assert.Equal("Screening HR", stages[1].GetProperty("labels").GetProperty("it-CH").GetString());

        using var again = await owner.GetAtAsync(Settings);
        Assert.Equal(slug, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("careers").GetProperty("slug").GetString());
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var page = await anonymous.GetAtAsync($"{Careers}/{slug}");
        var pageData = (await page.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Acme Careers", pageData.GetProperty("company_name").GetString());
        Assert.Equal("v3", pageData.GetProperty("consent_text_version").GetString());
        Assert.Equal(12, pageData.GetProperty("retention_months").GetInt32());

        using var more = await owner.PutAsJsonAsync(Settings, new { careers = new { slug = (string?)null, enabled = false, privacy_policy_url = (string?)null, company_name = (string?)null }, pipeline = new { stages = new[] { new { stage = "hr_screening", enabled = true } } } });
        var moreData = (await more.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, moreData.GetProperty("careers").GetProperty("slug").ValueKind);
        Assert.True(moreData.GetProperty("pipeline").GetProperty("stages")[1].GetProperty("enabled").GetBoolean());
        Assert.Equal("Phone screen", moreData.GetProperty("pipeline").GetProperty("stages")[1].GetProperty("labels").GetProperty("en").GetString());
        using var gone = await anonymous.GetAtAsync($"{Careers}/{slug}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Single(await StoredAsync(world.Tenant, _ => true));
    }

    /// <summary>An offer is signed once, and an offer that cannot be signed, a rejected candidate or erased data are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Offers_AreMarkedSigned()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingOffers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = await SeedOfferAsync(world.Tenant, OfferStatuses.Draft);
        var sent = await SeedOfferAsync(world.Tenant, OfferStatuses.Sent, sentAt: new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc));
        var declined = await SeedOfferAsync(world.Tenant, OfferStatuses.Declined);
        var expired = await SeedOfferAsync(world.Tenant, OfferStatuses.Expired);
        var rejected = await SeedOfferAsync(world.Tenant, OfferStatuses.Sent, stage: ApplicationStages.Rejected);
        var erased = await SeedOfferAsync(world.Tenant, OfferStatuses.Sent, anonymized: true);
        var orphan = await SeedOfferAsync(world.Tenant, OfferStatuses.Sent, withApplication: false);

        using var signedDraft = await owner.PostAsync(new Uri($"{Offers}/{draft}/mark-signed", UriKind.Relative), content: null);
        var draftData = (await signedDraft.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, signedDraft.StatusCode);
        Assert.Equal("signed", draftData.GetProperty("status").GetString());
        Assert.Equal("signed", draftData.GetProperty("signature_status").GetString());
        Assert.Equal("manual", draftData.GetProperty("signature_provider").GetString());
        Assert.NotEqual(JsonValueKind.Null, draftData.GetProperty("signed_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, draftData.GetProperty("sent_at").ValueKind);
        Assert.Equal(52000m, draftData.GetProperty("proposed_salary").GetDecimal());
        Assert.Equal("2027-03-01", draftData.GetProperty("start_date").GetString());

        using var signedSent = await owner.PostAsJsonAsync($"{Offers}/{sent}/mark-signed", new { signed_at = "2026-01-06T10:30:00Z" });
        var sentData = (await signedSent.ReadJsonAsync()).GetProperty("data");
        Assert.StartsWith("2026-01-06T10:30:00", sentData.GetProperty("signed_at").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("2026-01-05T09:00:00", sentData.GetProperty("sent_at").GetString(), StringComparison.Ordinal);
        using var again = await owner.PostAsJsonAsync($"{Offers}/{sent}/mark-signed", new { signed_at = "2030-01-01" });
        Assert.StartsWith("2026-01-06T10:30:00", (await again.ReadJsonAsync()).GetProperty("data").GetProperty("signed_at").GetString(), StringComparison.Ordinal);

        using var wasDeclined = await owner.PostAsJsonAsync($"{Offers}/{declined}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wasDeclined.StatusCode);
        Assert.True((await wasDeclined.ReadJsonAsync()).HasError("offer"));
        using var wasExpired = await owner.PostAsJsonAsync($"{Offers}/{expired}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wasExpired.StatusCode);
        using var wasRejected = await owner.PostAsJsonAsync($"{Offers}/{rejected}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.Conflict, wasRejected.StatusCode);
        using var wasErased = await owner.PostAsJsonAsync($"{Offers}/{erased}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.Conflict, wasErased.StatusCode);
        using var withoutApplication = await owner.PostAsJsonAsync($"{Offers}/{orphan}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.NotFound, withoutApplication.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Offers}/{Guid.NewGuid()}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var badDate = await owner.PostAsJsonAsync($"{Offers}/{draft}/mark-signed", new { signed_at = "yesterday-ish" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.True((await badDate.ReadJsonAsync()).HasError("signed_at"));
        using var denied = await reader.PostAsJsonAsync($"{Offers}/{declined}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private Task<IReadOnlyList<RecruitingCareersSettings>> StoredAsync(Guid tenant, Func<RecruitingCareersSettings, bool> filter) =>
        factory.InGlobalScopeAsync(async db =>
            (IReadOnlyList<RecruitingCareersSettings>)[.. (await db.Set<RecruitingCareersSettings>().IgnoreQueryFilters().Where(x => x.TenantId == tenant).ToListAsync()).Where(filter)]);

    private Task SeedForeignSettingsAsync(string slug) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var tenant = await TestData.AddTenantAsync(db, "Foreign " + slug);
            var settings = new RecruitingCareersSettings { CareersSlug = slug, CareersEnabled = true };
            settings.AssignTenant(tenant.Id);
            db.Add(settings);
            await db.SaveChangesAsync();
            return tenant.Id;
        });

    private Task<Guid> SeedOfferAsync(Guid tenant, string status, string stage = ApplicationStages.OfferExtended, bool anonymized = false, bool withApplication = true, DateTime? sentAt = null) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var applicationId = Guid.NewGuid();
            if (withApplication)
            {
                var position = new Position { Code = "P-" + Guid.NewGuid().ToString("N")[..6], Title = "Engineer" };
                position.AssignTenant(tenant);
                db.Add(position);
                var opening = new JobOpening { Reference = "JOB-" + Guid.NewGuid().ToString("N")[..6], PositionId = position.Id, LocationSite = "Lugano" };
                opening.AssignTenant(tenant);
                db.Add(opening);
                var application = new CandidateApplication
                {
                    Reference = "APP-" + Guid.NewGuid().ToString("N")[..6],
                    JobOpeningId = opening.Id,
                    FirstName = "Erased",
                    LastName = "Person",
                    Stage = stage,
                    AnonymizedAt = anonymized ? DateTime.UtcNow : null,
                };
                application.AssignTenant(tenant);
                db.Add(application);
                applicationId = application.Id;
            }

            var offer = new JobOffer
            {
                ApplicationId = applicationId,
                ProposedSalary = 52000m,
                Currency = "CHF",
                StartDate = new DateOnly(2027, 3, 1),
                WeeklyHours = 41.5m,
                Status = status,
                SignatureStatus = string.Equals(status, OfferStatuses.Declined, StringComparison.Ordinal) ? SignatureStatuses.Declined : SignatureStatuses.Pending,
                SentAt = sentAt,
            };
            offer.AssignTenant(tenant);
            db.Add(offer);
            await db.SaveChangesAsync();
            return offer.Id;
        });
}
