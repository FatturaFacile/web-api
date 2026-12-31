// <copyright file="HumanResourcesCareersJobsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public careers jobs, the job feeds and the application of a candidate over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesCareersJobsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Careers = "/api/v1/public/careers";
    private const string StandardTexts = /*lang=json,strict*/ """{"en":{"title":"Engineer","description":"Build things","requirements":"C#","benefits":"Gym"},"it-CH":{"title":"Ingegnere","description":"Costruisci"}}""";
    private const string DesignerTexts = /*lang=json,strict*/ """{"en":{"title":"Designer","description":"Draw things"},"it-CH":{"title":"Grafico","description":"Disegna"}}""";

    /// <summary>Only the published openings that are still open are listed, with their filters and the language asked for.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Jobs_ListOnlyThePublishedOpenings()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersJobs");
        var slug = await SeedPageAsync(world.Tenant);
        var refs = await SeedReferencesAsync(world.Tenant);
        var engineer = await SeedOpeningAsync(world.Tenant, refs.Position, refs.Department, JobOpeningStatuses.Published, "Lugano", "full_time", StandardTexts, salary: (50000m, 70000m));
        var designer = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Zurich", "part_time", DesignerTexts, closesAt: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));
        _ = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.InternalOnly, "Bern", "full_time", StandardTexts);
        _ = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Draft, "Basel", "full_time", StandardTexts);
        _ = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Geneva", "full_time", StandardTexts, closesAt: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var all = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs");
        var body = await all.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, body.GetProperty("data").GetArrayLength());
        Assert.Equal(2, body.GetProperty("meta").GetProperty("total").GetInt32());
        var job = body.GetProperty("data").EnumerateArray().Single(x => string.Equals(x.Id(), engineer.ToString(), StringComparison.Ordinal));
        Assert.Equal("Engineer", job.GetProperty("title").GetString());
        Assert.Equal("en", job.GetProperty("locale").GetString());
        Assert.Equal("Engineering", job.GetProperty("department_name").GetString());
        Assert.Equal(["en", "it-CH"], job.GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
        Assert.EndsWith($"/careers/{slug}/jobs/{engineer}", job.GetProperty("apply_url").GetString(), StringComparison.Ordinal);
        Assert.Equal("EUR", job.GetProperty("salary_range_public").GetProperty("currency").GetString());
        Assert.Equal("year", job.GetProperty("salary_range_public").GetProperty("period").GetString());

        using var italian = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?locale=it-CH&employment_type=full_time");
        var italianJob = (await italian.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal("Ingegnere", italianJob.GetProperty("title").GetString());
        Assert.Equal("it-CH", italianJob.GetProperty("locale").GetString());
        using var bySite = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?location_site=ZURICH");
        Assert.Equal([designer.ToString()], (await bySite.ReadJsonAsync()).Strings("id"));
        using var byDepartment = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?department_id={refs.Department}");
        Assert.Equal([engineer.ToString()], (await byDepartment.ReadJsonAsync()).Strings("id"));
        using var search = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?search=ingegnere");
        Assert.Equal([engineer.ToString()], (await search.ReadJsonAsync()).Strings("id"));
        using var page = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?per_page=1&page=2");
        Assert.Single((await page.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var unknownLocale = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?locale=xx");
        Assert.Equal(HttpStatusCode.OK, unknownLocale.StatusCode);
        using var badDepartment = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs?department_id=nope");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDepartment.StatusCode);
        using var unknownPage = await anonymous.GetAtAsync($"{Careers}/nobody-{Guid.NewGuid():N}/jobs");
        Assert.Equal(HttpStatusCode.NotFound, unknownPage.StatusCode);

        using var detail = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs/{engineer}?locale=it-CH");
        var detailData = (await detail.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Ingegnere", detailData.GetProperty("title").GetString());
        Assert.Equal("Costruisci", detailData.GetProperty("description").GetString());
        using var plain = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs/{engineer}");
        Assert.Equal("Build things", (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("description").GetString());
        using var unknownJob = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, unknownJob.StatusCode);
        using var withoutPage = await anonymous.GetAtAsync($"{Careers}/nobody-{Guid.NewGuid():N}/jobs/{engineer}");
        Assert.Equal(HttpStatusCode.NotFound, withoutPage.StatusCode);
    }

    /// <summary>The page names the languages the published openings are written in, and an internal opening is never shown.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Jobs_NeverShowAnInternalOpening_AndFeedTheCareersPageLanguages()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersJobsLocales");
        var slug = await SeedPageAsync(world.Tenant);
        var refs = await SeedReferencesAsync(world.Tenant);
        var internalOnly = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.InternalOnly, "Bern", "full_time", StandardTexts);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var before = await anonymous.GetAtAsync($"{Careers}/{slug}");
        Assert.Equal(["it-CH", "en"], (await before.ReadJsonAsync()).GetProperty("data").GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
        using var hidden = await anonymous.GetAtAsync($"{Careers}/{slug}/jobs/{internalOnly}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        _ = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Lugano", "full_time", /*lang=json,strict*/ """{"de-CH":{"title":"Ingenieur","description":"Bauen"},"x":{"title":"?"}}""", languages: """["de-CH","xx","fr-CH","fr-CH"]""");
        using var after = await anonymous.GetAtAsync($"{Careers}/{slug}");
        Assert.Equal(["de-CH", "fr-CH"], (await after.ReadJsonAsync()).GetProperty("data").GetProperty("available_locales").EnumerateArray().Select(x => x.GetString()));
    }

    /// <summary>The JSON and RSS feeds list one entry per published language, or only the language asked for.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Feeds_ListThePublishedJobs()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersFeeds");
        var slug = await SeedPageAsync(world.Tenant, company: "Acme & Co");
        var refs = await SeedReferencesAsync(world.Tenant);
        var engineer = await SeedOpeningAsync(world.Tenant, refs.Position, refs.Department, JobOpeningStatuses.Published, "Lugano", "full_time", StandardTexts, closesAt: new DateOnly(2099, 1, 31), salary: (50000m, 70000.5m));
        var bare = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Zurich", "part_time", /*lang=json,strict*/ """{"en":{"title":"Bare","description":"Line one\nLine <two>","requirements":"  ","benefits":"Gym"}}""", languages: "[]", salary: (null, 60000m));
        _ = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Draft, "Basel", "full_time", StandardTexts);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var json = await anonymous.GetAtAsync($"{Careers}/{slug}/feed.json");
        var feed = await json.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        Assert.Equal("1.0", feed.GetProperty("version").GetString());
        Assert.Equal("Acme & Co", feed.GetProperty("company").GetString());
        Assert.EndsWith("Z", feed.GetProperty("generated_at").GetString(), StringComparison.Ordinal);
        var jobs = feed.GetProperty("jobs").EnumerateArray().ToList();
        Assert.Equal(3, jobs.Count);
        var english = jobs.Single(x => string.Equals(x.GetProperty("id").GetString(), engineer.ToString(), StringComparison.Ordinal) && string.Equals(x.GetProperty("locale").GetString(), "en", StringComparison.Ordinal));
        Assert.Equal("Engineer", english.GetProperty("title").GetString());
        Assert.Equal("2099-01-31", english.GetProperty("valid_through").GetString());
        Assert.Contains("<h3>Requirements</h3><p>C#</p>", english.GetProperty("description_html").GetString(), StringComparison.Ordinal);
        Assert.Equal("Engineering", english.GetProperty("department").GetString());
        Assert.Equal(english.GetProperty("url").GetString(), english.GetProperty("apply_url").GetString());
        Assert.Equal(70000.5m, english.GetProperty("salary_range_public").GetProperty("max").GetDecimal());
        var noLanguage = jobs.Single(x => string.Equals(x.GetProperty("id").GetString(), bare.ToString(), StringComparison.Ordinal));
        Assert.Contains("Line one<br>\nLine &lt;two&gt;", noLanguage.GetProperty("description_html").GetString(), StringComparison.Ordinal);
        Assert.DoesNotContain("<h3>Requirements", noLanguage.GetProperty("description_html").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, noLanguage.GetProperty("department").ValueKind);
        Assert.Equal(JsonValueKind.Null, noLanguage.GetProperty("valid_through").ValueKind);

        using var italian = await anonymous.GetAtAsync($"{Careers}/{slug}/feed.json?locale=it-CH");
        var italianJobs = (await italian.ReadJsonAsync()).GetProperty("jobs").EnumerateArray().ToList();
        Assert.Equal(2, italianJobs.Count);
        Assert.Contains(italianJobs, x => string.Equals(x.GetProperty("title").GetString(), "Ingegnere", StringComparison.Ordinal));

        using var rss = await anonymous.GetAtAsync($"{Careers}/{slug}/feed.rss");
        Assert.Equal(HttpStatusCode.OK, rss.StatusCode);
        Assert.Equal("application/rss+xml", rss.Content.Headers.ContentType?.MediaType);
        var document = XDocument.Parse(await rss.Content.ReadAsStringAsync());
        XNamespace jobsNs = "urn:fatturafacile:jobs";
        var channel = document.Root!.Element("channel")!;
        Assert.Equal("2.0", document.Root.Attribute("version")?.Value);
        Assert.Equal("Acme & Co", channel.Element("title")?.Value);
        Assert.Equal("Join us", channel.Element("description")?.Value);
        Assert.Equal("en", channel.Element("language")?.Value);
        var items = channel.Elements("item").ToList();
        Assert.Equal(3, items.Count);
        var item = items.Single(x => string.Equals(x.Element("guid")!.Value, $"{engineer}-en", StringComparison.Ordinal));
        Assert.Equal("false", item.Element("guid")!.Attribute("isPermaLink")?.Value);
        Assert.Equal("Engineering", item.Element("category")?.Value);
        Assert.Equal("Lugano", item.Element(jobsNs + "location")?.Value);
        Assert.Equal("full_time", item.Element(jobsNs + "employmentType")?.Value);
        var salary = item.Element(jobsNs + "salary")!;
        Assert.Equal("50000.00", salary.Attribute("min")?.Value);
        Assert.Equal("70000.50", salary.Attribute("max")?.Value);
        Assert.Contains("<h3>What we offer</h3>", item.Element("description")!.Value, StringComparison.Ordinal);
        var onlyMax = items.Single(x => x.Element("guid")!.Value.StartsWith(bare.ToString(), StringComparison.Ordinal)).Element(jobsNs + "salary")!;
        Assert.Null(onlyMax.Attribute("min"));
        Assert.Equal("60000.00", onlyMax.Attribute("max")?.Value);

        using var rssItalian = await anonymous.GetAtAsync($"{Careers}/{slug}/feed.rss?locale=it-CH");
        var italianChannel = XDocument.Parse(await rssItalian.Content.ReadAsStringAsync()).Root!.Element("channel")!;
        Assert.Equal("it-CH", italianChannel.Element("language")?.Value);
        Assert.Equal("Unisciti a noi", italianChannel.Element("description")?.Value);
        using var missing = await anonymous.GetAtAsync($"{Careers}/nobody-{Guid.NewGuid():N}/feed.rss");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var missingJson = await anonymous.GetAtAsync($"{Careers}/nobody-{Guid.NewGuid():N}/feed.json");
        Assert.Equal(HttpStatusCode.NotFound, missingJson.StatusCode);
    }

    /// <summary>A candidate applies with a CV, the personal data are stored protected and the candidate lands in the first column.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Apply_StoresTheApplication_Protected()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersApply");
        var slug = await SeedPageAsync(world.Tenant, version: "v7", retentionMonths: 12);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Lugano", "full_time", StandardTexts);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var first = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative), Form("Ada", "Lovelace", "Ada@Example.test", version: "v7", locale: "it-CH"));
        var received = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Matches("^APP-\\d{8}-[A-Z0-9]{6}$", received.GetProperty("reference").GetString());
        Assert.Equal("Grazie, la tua candidatura è stata ricevuta.", received.GetProperty("message").GetString());

        using var second = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative), Form("Alan", "Turing", "alan@example.test", version: "v7", phone: "+41 79 000 00 00", cover: "Hello", locale: "en", cv: DocxBytes(), cvName: "cv.docx"));
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);

        var rows = await StoredApplicationsAsync(world.Tenant, opening);
        Assert.Equal(2, rows.Count);
        var ada = rows.Single(x => string.Equals(x.Locale, "it-CH", StringComparison.Ordinal));
        Assert.Equal(0, ada.BoardPosition);
        Assert.Equal(ApplicationStages.Applied, ada.Stage);
        Assert.Equal(ApplicationSources.CareersPage, ada.Source);
        Assert.Equal(CvParseStatuses.Pending, ada.CvParseStatus);
        Assert.Equal("v7", ada.ConsentTextVersion);
        Assert.Equal(12, ada.RetentionMonths);
        Assert.NotNull(ada.PrivacyConsentExpiresAt);
        Assert.Equal("application/pdf", ada.CvMimeType);
        Assert.Equal("cv.pdf", ada.CvOriginalName);
        Assert.StartsWith("recruiting/", ada.CvStorageKey, StringComparison.Ordinal);
        Assert.DoesNotContain("Ada", ada.FirstName, StringComparison.Ordinal);
        Assert.DoesNotContain("example.test", ada.Email, StringComparison.Ordinal);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
            Assert.Equal("ada@example.test", protector.Unprotect(ada.Email!));
            var alan = rows.Single(x => string.Equals(x.Locale, "en", StringComparison.Ordinal));
            Assert.Equal("Alan", protector.Unprotect(alan.FirstName));
            Assert.Equal("+41 79 000 00 00", protector.Unprotect(alan.Phone!));
            Assert.Equal("Hello", protector.Unprotect(alan.CoverLetter!));
            Assert.Equal(1, alan.BoardPosition);
            Assert.Equal("application/vnd.openxmlformats-officedocument.wordprocessingml.document", alan.CvMimeType);
        }

        using var duplicate = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative), Form("Ada", "Again", "ADA@example.test", version: "v7"));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        await RejectAsync(ada.Id);
        using var afterRejection = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative), Form("Ada", "Again", "ada@example.test", version: "v7"));
        Assert.Equal(HttpStatusCode.Created, afterRejection.StatusCode);
    }

    /// <summary>An application that breaks a rule, names no open job or comes from a robot is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Apply_RefusesWhatBreaksTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCareersApplyRules");
        var slug = await SeedPageAsync(world.Tenant, version: "v2");
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.Published, "Lugano", "full_time", StandardTexts);
        var internalOnly = await SeedOpeningAsync(world.Tenant, refs.Position, null, JobOpeningStatuses.InternalOnly, "Bern", "full_time", StandardTexts);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var url = new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative);

        // A form without any part cannot be read at all, so only the empty honeypot field is sent
        using var empty = await anonymous.PostAsync(url, new MultipartFormDataContent { { new StringContent(string.Empty), "website" } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "first_name", "last_name", "email", "locale", "consent_accepted", "consent_text_version", "cv" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        using var broken = await anonymous.PostAsync(url, Form(new string('f', 101), new string('l', 101), "no-at-sign", version: "v2", phone: new string('9', 51), cover: new string('c', 20_001), locale: "xx", consent: "no", website: "http://spam.test", cv: Encoding.UTF8.GetBytes("plain text"), cvName: "cv.txt"));
        var brokenErrors = await broken.ReadJsonAsync();
        foreach (var key in new[] { "first_name", "last_name", "email", "phone", "cover_letter", "locale", "consent_accepted", "website", "cv" })
        {
            Assert.True(brokenErrors.HasError(key), key);
        }

        using var oldVersion = await anonymous.PostAsync(url, Form("Ada", "Lovelace", "ada@example.test", version: "v1"));
        Assert.True((await oldVersion.ReadJsonAsync()).HasError("consent_text_version"));
        using var fakePdf = await anonymous.PostAsync(url, Form("Ada", "Lovelace", "ada@example.test", version: "v2", cv: Encoding.UTF8.GetBytes("not a pdf"), cvName: "cv.pdf"));
        Assert.True((await fakePdf.ReadJsonAsync()).HasError("cv"));
        using var tooBig = await anonymous.PostAsync(url, Form("Ada", "Lovelace", "ada@example.test", version: "v2", cv: [.. "%PDF-"u8, .. new byte[(5 * 1024 * 1024) + 10]]));
        Assert.True((await tooBig.ReadJsonAsync()).HasError("cv"));
        foreach (var accepted in new[] { "1", "true", "on", "yes" })
        {
            using var ok = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{opening}/apply", UriKind.Relative), Form("Ada", "Lovelace", $"{accepted}@example.test", version: "v2", consent: accepted));
            Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
        }

        using var notOpen = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{internalOnly}/apply", UriKind.Relative), Form("Ada", "Lovelace", "ada@example.test", version: "v2"));
        Assert.Equal(HttpStatusCode.NotFound, notOpen.StatusCode);
        using var unknownJob = await anonymous.PostAsync(new Uri($"{Careers}/{slug}/jobs/{Guid.NewGuid()}/apply", UriKind.Relative), Form("Ada", "Lovelace", "ada@example.test", version: "v2"));
        Assert.Equal(HttpStatusCode.NotFound, unknownJob.StatusCode);
        using var unknownPage = await anonymous.PostAsync(new Uri($"{Careers}/nobody-{Guid.NewGuid():N}/jobs/{opening}/apply", UriKind.Relative), Form("Ada", "Lovelace", "ada@example.test", version: "v2"));
        Assert.Equal(HttpStatusCode.NotFound, unknownPage.StatusCode);
    }

    private static byte[] PdfBytes() => [.. "%PDF-1.4 sample"u8];

    private static byte[] DocxBytes() => [0x50, 0x4B, 0x03, 0x04, 0x01, 0x02];

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat test fixture builder.")]
    private static MultipartFormDataContent Form(
        string first,
        string last,
        string email,
        string version,
        string? phone = null,
        string? cover = null,
        string locale = "en",
        string consent = "1",
        string? website = null,
        byte[]? cv = null,
        string cvName = "cv.pdf")
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(first), "first_name" },
            { new StringContent(last), "last_name" },
            { new StringContent(email), "email" },
            { new StringContent(locale), "locale" },
            { new StringContent(consent), "consent_accepted" },
            { new StringContent(version), "consent_text_version" },
        };
        if (phone is not null)
        {
            form.Add(new StringContent(phone), "phone");
        }

        if (cover is not null)
        {
            form.Add(new StringContent(cover), "cover_letter");
        }

        if (website is not null)
        {
            form.Add(new StringContent(website), "website");
        }

        form.Add(new ByteArrayContent(cv ?? PdfBytes()), "cv", cvName);
        return form;
    }

    private Task<IReadOnlyList<CandidateApplication>> StoredApplicationsAsync(Guid tenant, Guid opening) =>
        factory.InGlobalScopeAsync(async db =>
            (IReadOnlyList<CandidateApplication>)await db.Set<CandidateApplication>().IgnoreQueryFilters().Where(x => x.TenantId == tenant && x.JobOpeningId == opening).OrderBy(x => x.BoardPosition).ToListAsync());

    private Task RejectAsync(Guid application) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<CandidateApplication>().IgnoreQueryFilters().SingleAsync(x => x.Id == application);
            row.Stage = ApplicationStages.Rejected;
            await db.SaveChangesAsync();
            return 0;
        });

    private Task<string> SeedPageAsync(Guid tenant, string? company = null, string version = "v1", int retentionMonths = 6) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var slug = "jobs-" + Guid.NewGuid().ToString("N")[..10];
            var settings = new RecruitingCareersSettings
            {
                CareersSlug = slug,
                CareersEnabled = true,
                CompanyName = company,
                Intro = /*lang=json,strict*/ """{"it-CH":"Unisciti a noi","en":"Join us"}""",
                ConsentTextVersion = version,
                RetentionDefaultMonths = retentionMonths,
            };
            settings.AssignTenant(tenant);
            db.Add(settings);
            await db.SaveChangesAsync();
            return slug;
        });

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat test fixture builder.")]
    private Task<Guid> SeedOpeningAsync(
        Guid tenant,
        Guid position,
        Guid? department,
        string status,
        string site,
        string type,
        string translations,
        string languages = """["en","it-CH"]""",
        DateOnly? closesAt = null,
        (decimal? Min, decimal? Max)? salary = null) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var opening = new JobOpening
            {
                Reference = "JOB-SEED-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                PositionId = position,
                DepartmentId = department,
                LocationSite = site,
                EmploymentType = type,
                Status = status,
                PublishedLanguages = languages,
                Translations = translations,
                PublishedAt = string.Equals(status, JobOpeningStatuses.Draft, StringComparison.Ordinal) ? null : DateTime.UtcNow.AddMinutes(-site.Length),
                ClosesAt = closesAt,
                SalaryMin = salary?.Min,
                SalaryMax = salary?.Max,
                SalaryCurrency = salary is null ? null : "EUR",
            };
            opening.AssignTenant(tenant);
            db.Add(opening);
            await db.SaveChangesAsync();
            return opening.Id;
        });

    private Task<References> SeedReferencesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "ENG", Name = "Engineering" };
            var position = new Position { Code = "POS-E", Title = "Engineer", HeadcountBudget = 50, DepartmentId = department.Id };
            department.AssignTenant(tenant);
            position.AssignTenant(tenant);
            db.AddRange(department, position);
            await db.SaveChangesAsync();
            return new References(department.Id, position.Id);
        });

    private sealed record References(Guid Department, Guid Position);
}
