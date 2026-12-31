// <copyright file="HumanResourcesJobOpeningsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The job openings of the recruiting module over HTTP: creating, changing, publishing, closing and the board.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesJobOpeningsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Openings = "/api/v1/hr/recruiting/job-openings";

    /// <summary>Openings are validated field by field, and a published language needs a title and a description.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Openings_AreValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOpeningsRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);

        using var empty = await owner.PostAsJsonAsync(Openings, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "position_id", "location_site", "employment_type", "published_languages", "translations" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        using var invalid = await owner.PostAsJsonAsync(Openings, new
        {
            position_id = Guid.NewGuid(),
            location_site = new string('s', 151),
            employment_type = "forever",
            openings_count = 1001,
            salary_range_public = new { min = -1, max = "abc", currency = "USD" },
            published_languages = new[] { "xx", "en", "en" },
            translations = new { en = new { title = new string('t', 201), description = new string('d', 20_001) }, de = 5 },
            closes_at = "not-a-date",
        });
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[]
        {
            "position_id", "location_site", "employment_type", "openings_count", "salary_range_public.min", "salary_range_public.max", "salary_range_public.currency",
            "published_languages.0", "published_languages.2", "translations.en.title", "translations.en.description", "translations.de", "closes_at",
        })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        using var range = await owner.PostAsJsonAsync(Openings, Body(refs.Position, salary: new { min = 90, max = 80, currency = "EUR" }));
        Assert.True((await range.ReadJsonAsync()).HasError("salary_range_public.max"));
        using var count = await owner.PostAsJsonAsync(Openings, Body(refs.Position, count: 0));
        Assert.True((await count.ReadJsonAsync()).HasError("openings_count"));
        using var noLanguage = await owner.PostAsJsonAsync(Openings, Body(refs.Position, languages: []));
        Assert.True((await noLanguage.ReadJsonAsync()).HasError("published_languages"));
        using var shape = await owner.PostAsJsonAsync(Openings, Body(refs.Position, translations: new[] { 1 }));
        Assert.True((await shape.ReadJsonAsync()).HasError("translations"));
        using var missingText = await owner.PostAsJsonAsync(Openings, Body(refs.Position, languages: ["en", "fr-CH"]));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingText.StatusCode);
        var missing = await missingText.ReadJsonAsync();
        Assert.True(missing.HasError("translations.fr-CH.title"));
        Assert.True(missing.HasError("translations.fr-CH.description"));
        using var denied = await reader.PostAsJsonAsync(Openings, Body(refs.Position));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var deniedList = await reader.GetAtAsync(Openings);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    /// <summary>An opening is created as a draft, shown, changed in part and listed with its filters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Openings_AreCreated_Changed_Shown_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOpeningsCrud");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);

        using var created = await owner.PostAsJsonAsync(Openings, Body(refs.Position, languages: ["en", "it-CH"], salary: new { min = 70000, max = "90000.456", currency = "CHF" }, closesAt: "2099-12-31"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var opening = (await created.ReadJsonAsync()).GetProperty("data");
        var id = opening.Id();
        Assert.Equal("draft", opening.GetProperty("status").GetString());
        Assert.StartsWith($"JOB-{DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}-", opening.GetProperty("reference").GetString(), StringComparison.Ordinal);
        Assert.Equal("Engineer", opening.GetProperty("position_title").GetString());
        Assert.Equal("Engineering", opening.GetProperty("department_name").GetString());
        Assert.Equal(refs.Department, opening.GetProperty("department_id").GetGuid());
        Assert.Equal("CHF", opening.GetProperty("salary_range_public").GetProperty("currency").GetString());
        Assert.Equal(90000.46m, opening.GetProperty("salary_range_public").GetProperty("max").GetDecimal());
        Assert.Equal(["en", "it-CH"], opening.GetProperty("published_languages").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(0, opening.GetProperty("applications_count").GetInt32());
        Assert.Equal("2099-12-31", opening.GetProperty("closes_at").GetString());
        Assert.Equal("Costruisci", opening.GetProperty("translations").GetProperty("it-CH").GetProperty("description").GetString());

        using var show = await owner.GetAtAsync($"{Openings}/{id}");
        Assert.Equal(id, (await show.ReadJsonAsync()).GetProperty("data").Id());
        using var missing = await owner.GetAtAsync($"{Openings}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var changed = await owner.PutAsJsonAsync($"{Openings}/{id}", new
        {
            location_site = "Zurich",
            employment_type = "part_time",
            salary_range_public = (object?)null,
            published_languages = new[] { "en", "de-CH" },
            translations = new Dictionary<string, object> { ["de-CH"] = new { title = "  Ingenieur  ", description = "Bauen" } },
            closes_at = (string?)null,
        });
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var after = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Zurich", after.GetProperty("location_site").GetString());
        Assert.Equal("part_time", after.GetProperty("employment_type").GetString());
        Assert.Equal(JsonValueKind.Null, after.GetProperty("salary_range_public").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("closes_at").ValueKind);
        Assert.Equal("Ingenieur", after.GetProperty("translations").GetProperty("de-CH").GetProperty("title").GetString());
        Assert.Equal("Engineer", after.GetProperty("translations").GetProperty("en").GetProperty("title").GetString());
        Assert.True(after.GetProperty("translations").TryGetProperty("it-CH", out _));

        using var untouched = await owner.PutAsJsonAsync($"{Openings}/{id}", new { });
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        using var blank = await owner.PutAsJsonAsync($"{Openings}/{id}", new { location_site = (string?)null });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        using var incomplete = await owner.PutAsJsonAsync($"{Openings}/{id}", new { published_languages = new[] { "fr-CH" } });
        Assert.True((await incomplete.ReadJsonAsync()).HasError("translations.fr-CH.title"));
        using var unknown = await owner.PutAsJsonAsync($"{Openings}/{Guid.NewGuid()}", new { location_site = "Bern" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var otherPosition = await owner.PutAsJsonAsync($"{Openings}/{id}", new { position_id = refs.Solo });
        Assert.Equal(HttpStatusCode.OK, otherPosition.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await otherPosition.ReadJsonAsync()).GetProperty("data").GetProperty("department_id").ValueKind);

        using var drafts = await owner.GetAtAsync($"{Openings}?status=draft&per_page=10");
        var draftBody = await drafts.ReadJsonAsync();
        Assert.Contains(id, draftBody.Strings("id"));
        using var published = await owner.GetAtAsync($"{Openings}?status=published");
        Assert.Empty((await published.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var byDepartment = await owner.GetAtAsync($"{Openings}?department_id={refs.Department}");
        Assert.Empty((await byDepartment.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var search = await owner.GetAtAsync($"{Openings}?search=INGENIEUR");
        Assert.Contains(id, (await search.ReadJsonAsync()).Strings("id"));
        using var site = await owner.GetAtAsync($"{Openings}?search=zurich");
        Assert.Contains(id, (await site.ReadJsonAsync()).Strings("id"));
        using var noMatch = await owner.GetAtAsync($"{Openings}?search=nothing-like-this");
        Assert.Empty((await noMatch.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var badDepartment = await owner.GetAtAsync($"{Openings}?department_id=nope");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDepartment.StatusCode);
    }

    /// <summary>The vacant headcount of the position limits the openings that are created, changed and published.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Openings_AreLimited_ByTheVacantHeadcount()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOpeningsVacancy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);

        using var tooMany = await owner.PostAsJsonAsync(Openings, Body(refs.Solo, count: 2));
        Assert.Equal(HttpStatusCode.Conflict, tooMany.StatusCode);
        var first = (await (await owner.PostAsJsonAsync(Openings, Body(refs.Solo))).ReadJsonAsync()).GetProperty("data").Id();
        var second = (await (await owner.PostAsJsonAsync(Openings, Body(refs.Solo))).ReadJsonAsync()).GetProperty("data").Id();

        using var publishFirst = await owner.PostAsJsonAsync($"{Openings}/{first}/publish", new { });
        Assert.Equal(HttpStatusCode.OK, publishFirst.StatusCode);
        using var publishSecond = await owner.PostAsJsonAsync($"{Openings}/{second}/publish", new { });
        Assert.Equal(HttpStatusCode.Conflict, publishSecond.StatusCode);
        using var noRoom = await owner.PostAsJsonAsync(Openings, Body(refs.Solo));
        Assert.Equal(HttpStatusCode.Conflict, noRoom.StatusCode);

        using var grow = await owner.PutAsJsonAsync($"{Openings}/{first}", new { openings_count = 2 });
        Assert.Equal(HttpStatusCode.Conflict, grow.StatusCode);
        using var move = await owner.PutAsJsonAsync($"{Openings}/{second}", new { position_id = refs.Position, openings_count = 3 });
        Assert.Equal(HttpStatusCode.OK, move.StatusCode);
        using var moveOpen = await owner.PutAsJsonAsync($"{Openings}/{first}", new { position_id = refs.Position });
        Assert.Equal(HttpStatusCode.OK, moveOpen.StatusCode);

        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<JobOpening>().IgnoreQueryFilters().SingleAsync(x => x.Id == Guid.Parse(second));
            row.HiresCount = 2;
            await db.SaveChangesAsync();
            return 0;
        });
        using var belowHires = await owner.PutAsJsonAsync($"{Openings}/{second}", new { openings_count = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowHires.StatusCode);
        Assert.True((await belowHires.ReadJsonAsync()).HasError("openings_count"));
    }

    /// <summary>An opening is published for everyone or for internal candidates, closed once, and a closed opening cannot be published again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Openings_ArePublished_AndClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOpeningsLifecycle");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var id = (await (await owner.PostAsJsonAsync(Openings, Body(refs.Position))).ReadJsonAsync()).GetProperty("data").Id();
        var incomplete = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Draft, languages: """["en"]""", translations: /*lang=json,strict*/ """{"en":{"title":"Only a title"}}""");

        using var internalOnly = await owner.PostAsJsonAsync($"{Openings}/{id}/publish", new { internal_only = true });
        var internalData = (await internalOnly.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("internal_only", internalData.GetProperty("status").GetString());
        var publishedAt = internalData.GetProperty("published_at").GetString();
        Assert.NotNull(publishedAt);
        using var everyone = await owner.PostAsync(new Uri($"{Openings}/{id}/publish", UriKind.Relative), content: null);
        var everyoneData = (await everyone.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("published", everyoneData.GetProperty("status").GetString());
        Assert.Equal(publishedAt, everyoneData.GetProperty("published_at").GetString());
        using var badFlag = await owner.PostAsJsonAsync($"{Openings}/{id}/publish", new { internal_only = "maybe" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        using var notComplete = await owner.PostAsJsonAsync($"{Openings}/{incomplete}/publish", new { });
        Assert.Equal(HttpStatusCode.Conflict, notComplete.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Openings}/{Guid.NewGuid()}/publish", new { });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var noOutcome = await owner.PostAsJsonAsync($"{Openings}/{id}/close", new { });
        Assert.True((await noOutcome.ReadJsonAsync()).HasError("outcome"));
        using var wrongOutcome = await owner.PostAsJsonAsync($"{Openings}/{id}/close", new { outcome = "done" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongOutcome.StatusCode);
        using var missingClose = await owner.PostAsJsonAsync($"{Openings}/{Guid.NewGuid()}/close", new { outcome = "filled" });
        Assert.Equal(HttpStatusCode.NotFound, missingClose.StatusCode);
        using var filled = await owner.PostAsJsonAsync($"{Openings}/{id}/close", new { outcome = "filled" });
        var filledData = (await filled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("closed_filled", filledData.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, filledData.GetProperty("closed_at").ValueKind);
        using var again = await owner.PostAsJsonAsync($"{Openings}/{id}/close", new { outcome = "cancelled" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var reopen = await owner.PostAsJsonAsync($"{Openings}/{id}/publish", new { });
        Assert.Equal(HttpStatusCode.Conflict, reopen.StatusCode);

        var other = (await (await owner.PostAsJsonAsync(Openings, Body(refs.Position))).ReadJsonAsync()).GetProperty("data").Id();
        using var cancelled = await owner.PostAsJsonAsync($"{Openings}/{other}/close", new { outcome = "cancelled" });
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    /// <summary>The board groups the applications by stage, searches the protected names and counts the applications in the list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Board_GroupsTheApplications_ByStage()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOpeningsBoard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        _ = await SeedCandidateAsync(world.Tenant, opening, "Ada", "Lovelace", "ada@example.test", ApplicationStages.Applied, 1);
        _ = await SeedCandidateAsync(world.Tenant, opening, "Alan", "Turing", "alan@example.test", ApplicationStages.Applied, 0, skills: """["C#","SQL"]""");
        _ = await SeedCandidateAsync(world.Tenant, opening, "Grace", "Hopper", "grace@example.test", ApplicationStages.HrScreening, 0);
        _ = await SeedCandidateAsync(world.Tenant, opening, "Erased", "Person", null, ApplicationStages.Rejected, 0, anonymized: true);
        var otherOpening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Draft);
        _ = await SeedCandidateAsync(world.Tenant, otherOpening, "Other", "Opening", "other@example.test", ApplicationStages.Applied, 0);

        using var board = await owner.GetAtAsync($"{Openings}/{opening}/board");
        var data = (await board.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(opening.ToString(), data.GetProperty("job_opening").Id());
        Assert.Equal(4, data.GetProperty("job_opening").GetProperty("applications_count").GetInt32());
        var stages = data.GetProperty("stages").EnumerateArray().ToList();
        Assert.Equal(["applied", "hr_screening", "technical_interview", "manager_interview", "offer_extended", "hired", "rejected"], stages.Select(x => x.GetProperty("stage").GetString()));
        Assert.All(stages, x => Assert.False(string.IsNullOrEmpty(x.GetProperty("label").GetString())));
        Assert.Equal([2, 1, 0, 0, 0, 0, 1], stages.Select(x => x.GetProperty("count").GetInt32()));
        var applied = stages[0].GetProperty("applications").EnumerateArray().ToList();
        Assert.Equal(["Alan Turing", "Ada Lovelace"], applied.Select(x => x.GetProperty("full_name").GetString()));
        Assert.Equal("alan@example.test", applied[0].GetProperty("email").GetString());
        Assert.Equal(["C#", "SQL"], applied[0].GetProperty("skills").EnumerateArray().Select(x => x.GetString()));
        Assert.False(applied[0].GetProperty("is_anonymized").GetBoolean());
        Assert.Equal(JsonValueKind.Null, applied[0].GetProperty("average_score").ValueKind);
        var erased = stages[6].GetProperty("applications")[0];
        Assert.True(erased.GetProperty("is_anonymized").GetBoolean());
        Assert.Equal("Erased Person", erased.GetProperty("full_name").GetString());
        Assert.Equal(JsonValueKind.Null, erased.GetProperty("email").ValueKind);

        using var searched = await owner.GetAtAsync($"{Openings}/{opening}/board?search=HOPPER");
        Assert.Equal([0, 1, 0, 0, 0, 0, 0], (await searched.ReadJsonAsync()).GetProperty("data").GetProperty("stages").EnumerateArray().Select(x => x.GetProperty("count").GetInt32()));
        using var byEmail = await owner.GetAtAsync($"{Openings}/{opening}/board?search=ada@");
        Assert.Equal(1, (await byEmail.ReadJsonAsync()).GetProperty("data").GetProperty("stages")[0].GetProperty("count").GetInt32());
        using var unknown = await owner.GetAtAsync($"{Openings}/{Guid.NewGuid()}/board");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static object Body(
        Guid position,
        int? count = null,
        string[]? languages = null,
        object? salary = null,
        object? translations = null,
        string? closesAt = null)
    {
        var texts = translations ?? new Dictionary<string, object>
        {
            ["en"] = new { title = "Engineer", description = "Build things", requirements = "C#", benefits = "Gym" },
            ["it-CH"] = new { title = "Ingegnere", description = "Costruisci" },
            ["de-CH"] = new { title = "Ingenieur", description = "Bauen" },
        };
        var body = new Dictionary<string, object?>
        {
            ["position_id"] = position,
            ["location_site"] = "Lugano",
            ["employment_type"] = "full_time",
            ["published_languages"] = languages ?? ["en"],
            ["translations"] = texts,
        };
        if (count is not null)
        {
            body["openings_count"] = count;
        }

        if (salary is not null)
        {
            body["salary_range_public"] = salary;
        }

        if (closesAt is not null)
        {
            body["closes_at"] = closesAt;
        }

        return body;
    }

    private Task<Guid> SeedOpeningAsync(Guid tenant, Guid position, string status, string languages = """["en"]""", string translations = /*lang=json,strict*/ """{"en":{"title":"Seeded","description":"Seeded text"}}""") =>
        factory.InGlobalScopeAsync(async db =>
        {
            var opening = new JobOpening
            {
                Reference = "JOB-SEED-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                PositionId = position,
                LocationSite = "Seeded site",
                Status = status,
                PublishedLanguages = languages,
                Translations = translations,
            };
            opening.AssignTenant(tenant);
            db.Add(opening);
            await db.SaveChangesAsync();
            return opening.Id;
        });

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat test fixture builder.")]
    private async Task<Guid> SeedCandidateAsync(Guid tenant, Guid opening, string first, string last, string? email, string stage, int position, string skills = "[]", bool anonymized = false)
    {
        string? Protect(string? value, ISecretProtector protector) => value is null || anonymized ? value : protector.Protect(value);
        await using var scope = factory.Services.CreateAsyncScope();
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
        return await factory.InGlobalScopeAsync(async db =>
        {
            var application = new CandidateApplication
            {
                Reference = "APP-SEED-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                JobOpeningId = opening,
                FirstName = Protect(first, protector)!,
                LastName = Protect(last, protector)!,
                Email = Protect(email, protector),
                Stage = stage,
                BoardPosition = position,
                Skills = skills,
                AnonymizedAt = anonymized ? DateTime.UtcNow : null,
            };
            application.AssignTenant(tenant);
            db.Add(application);
            await db.SaveChangesAsync();
            return application.Id;
        });
    }

    private Task<References> SeedReferencesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "ENG", Name = "Engineering" };
            var position = new Position { Code = "POS-E", Title = "Engineer", HeadcountBudget = 3, DepartmentId = department.Id };
            var solo = new Position { Code = "POS-S", Title = "Solo", HeadcountBudget = 1 };
            department.AssignTenant(tenant);
            position.AssignTenant(tenant);
            solo.AssignTenant(tenant);
            db.AddRange(department, position, solo);
            await db.SaveChangesAsync();
            return new References(department.Id, position.Id, solo.Id);
        });

    private sealed record References(Guid Department, Guid Position, Guid Solo);
}
