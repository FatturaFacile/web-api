// <copyright file="HumanResourcesCandidateApplicationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The candidate applications of the recruiting module over HTTP: entering, listing, the CV, the pipeline, consent, erasure, scorecards, offers and hiring.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesCandidateApplicationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/hr/recruiting";
    private const string Applications = Base + "/applications";

    /// <summary>An application is entered by hand with its personal data stored protected, and the input is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_AreEnteredByHand()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesEnter");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var closed = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.ClosedFilled);

        using var empty = await owner.PostAsync(new Uri(Applications, UriKind.Relative), new MultipartFormDataContent());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "job_opening_id", "first_name", "last_name", "email" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var broken = Form(Guid.NewGuid(), new string('f', 101), new string('l', 101), "no-at-sign", cv: "plain text"u8.ToArray(), cvName: "cv.txt");
        broken.Add(new StringContent(new string('9', 51)), "phone");
        broken.Add(new StringContent(new string('c', 20_001)), "cover_letter");
        broken.Add(new StringContent("xx"), "locale");
        broken.Add(new StringContent("xx"), "source");
        broken.Add(new StringContent("7"), "retention_months");
        using var invalid = await owner.PostAsync(new Uri(Applications, UriKind.Relative), broken);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "job_opening_id", "first_name", "last_name", "email", "phone", "cover_letter", "locale", "source", "retention_months", "cv" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        var huge = Form(opening, "Big", "File", "big@example.test", cv: [.. "%PDF-"u8, .. new byte[(5 * 1024 * 1024) + 10]]);
        using var tooBig = await owner.PostAsync(new Uri(Applications, UriKind.Relative), huge);
        Assert.True((await tooBig.ReadJsonAsync()).HasError("cv"));

        using var denied = await reader.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Ada", "Lovelace", "ada@example.test"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var full = Form(opening, "Ada", "Lovelace", "Ada@Example.test", cv: PdfBytes());
        full.Add(new StringContent("it-CH"), "locale");
        full.Add(new StringContent("referral"), "source");
        full.Add(new StringContent("12"), "retention_months");
        full.Add(new StringContent("+41 79 000 00 00"), "phone");
        full.Add(new StringContent("Hello"), "cover_letter");
        using var created = await owner.PostAsync(new Uri(Applications, UriKind.Relative), full);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("applied", data.GetProperty("stage").GetString());
        Assert.Equal("referral", data.GetProperty("source").GetString());
        Assert.Equal("it-CH", data.GetProperty("locale").GetString());
        Assert.Equal("Ada Lovelace", data.GetProperty("full_name").GetString());
        Assert.Equal("ada@example.test", data.GetProperty("email").GetString());
        Assert.Equal("Hello", data.GetProperty("cover_letter").GetString());
        Assert.Equal("pending", data.GetProperty("cv_parse_status").GetString());
        Assert.Equal("cv.pdf", data.GetProperty("cv").GetProperty("file_name").GetString());
        Assert.Equal("manual", data.GetProperty("consent").GetProperty("text_version").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("consent").GetProperty("expires_at").ValueKind);
        Assert.StartsWith("APP-", data.GetProperty("reference").GetString(), StringComparison.Ordinal);
        Assert.Equal(opening.ToString(), data.GetProperty("job_opening_id").GetString());
        var history = Assert.Single(data.GetProperty("history").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, history.GetProperty("from_stage").ValueKind);
        Assert.Equal("applied", history.GetProperty("to_stage").GetString());

        var stored = await StoredAsync(Guid.Parse(data.GetProperty("id").GetString()!));
        Assert.NotEqual("Ada", stored.FirstName);
        Assert.NotNull(stored.CvStorageKey);
        Assert.Equal(12, stored.RetentionMonths);

        using var plain = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Bob", "Babbage", "bob@example.test"));
        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var plainData = (await plain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, plainData.GetProperty("cv").ValueKind);
        Assert.Equal("not_provided", plainData.GetProperty("cv_parse_status").GetString());
        Assert.Equal("manual", plainData.GetProperty("source").GetString());
        Assert.Equal(1, plainData.GetProperty("board_position").GetInt32());

        using var duplicate = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Ada", "Again", "ADA@example.test"));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        using var notOpen = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(closed, "Eve", "Late", "eve@example.test"));
        Assert.Equal(HttpStatusCode.Conflict, notOpen.StatusCode);
    }

    /// <summary>The list filters by opening, stage, text and consent, and an application is shown with its details.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_AreListedAndShown()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var first = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var second = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var ada = await SeedCandidateAsync(world.Tenant, new CandidateSeed(first, "Ada", "Lovelace", "ada@list.test", ApplicationStages.Applied) { ConsentExpiresInDays = 5 });
        var bob = await SeedCandidateAsync(world.Tenant, new CandidateSeed(first, "Bob", "Babbage", "bob@list.test", ApplicationStages.HrScreening) { ConsentExpiresInDays = 100 });
        var cleo = await SeedCandidateAsync(world.Tenant, new CandidateSeed(second, "Cleo", "Patra", "cleo@list.test", ApplicationStages.Applied) { ConsentExpiresInDays = -3 });
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(second, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true, ConsentExpiresInDays = 2 });

        using var all = await owner.GetAtAsync($"{Applications}?per_page=50");
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        var allIds = (await all.ReadJsonAsync()).Strings("id");
        foreach (var id in new[] { ada, bob, cleo, erased })
        {
            Assert.Contains(id.ToString(), allIds);
        }

        Assert.Equal(allIds.Length, allIds.Distinct().Count());
        using var byOpening = await owner.GetAtAsync($"{Applications}?per_page=50&job_opening_id={second}");
        var openingIds = (await byOpening.ReadJsonAsync()).Strings("id");
        Assert.Contains(cleo.ToString(), openingIds);
        Assert.DoesNotContain(ada.ToString(), openingIds);
        using var byStage = await owner.GetAtAsync($"{Applications}?per_page=50&stage=hr_screening");
        Assert.Equal([bob.ToString()], (await byStage.ReadJsonAsync()).Strings("id"));
        using var byName = await owner.GetAtAsync($"{Applications}?search=LOVELACE");
        Assert.Equal([ada.ToString()], (await byName.ReadJsonAsync()).Strings("id"));
        using var byEmail = await owner.GetAtAsync($"{Applications}?search=bob@list");
        Assert.Equal([bob.ToString()], (await byEmail.ReadJsonAsync()).Strings("id"));
        using var byReference = await owner.GetAtAsync($"{Applications}?search=app-seed");
        Assert.Contains(cleo.ToString(), (await byReference.ReadJsonAsync()).Strings("id"));
        using var noMatch = await owner.GetAtAsync($"{Applications}?search=nobody-like-this");
        Assert.Empty((await noMatch.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var expiring = await owner.GetAtAsync($"{Applications}?per_page=50&consent_expiring_within_days=10");
        var expiringIds = (await expiring.ReadJsonAsync()).Strings("id");
        Assert.Contains(ada.ToString(), expiringIds);
        Assert.DoesNotContain(bob.ToString(), expiringIds);
        Assert.DoesNotContain(cleo.ToString(), expiringIds);
        Assert.DoesNotContain(erased.ToString(), expiringIds);
        using var badOpening = await owner.GetAtAsync($"{Applications}?job_opening_id=nope");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badOpening.StatusCode);
        using var readerList = await reader.GetAtAsync($"{Applications}?per_page=50");
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);

        using var shown = await owner.GetAtAsync($"{Applications}/{ada}");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Ada", data.GetProperty("first_name").GetString());
        Assert.Equal("ada@list.test", data.GetProperty("email").GetString());
        Assert.Equal("Seeded", data.GetProperty("job_opening_title").GetString());
        Assert.Equal(0, data.GetProperty("scorecards_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("average_score").ValueKind);
        Assert.False(data.GetProperty("is_anonymized").GetBoolean());
        Assert.Empty(data.GetProperty("history").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("offer").ValueKind);
        using var shownErased = await reader.GetAtAsync($"{Applications}/{erased}");
        Assert.True((await shownErased.ReadJsonAsync()).GetProperty("data").GetProperty("is_anonymized").GetBoolean());
        using var missing = await owner.GetAtAsync($"{Applications}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The notes and the phone number change, the CV is downloaded and parsed again, and an erased candidate is left alone.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_AreUpdated_AndTheirCvIsServed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesCv");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        using var created = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Ada", "Lovelace", "ada@cv.test", cv: PdfBytes()));
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        using var plain = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Bob", "Babbage", "bob@cv.test"));
        var plainId = (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });

        using var tooLong = await PatchAsync(owner, $"{Applications}/{id}", new { notes = new string('n', 20_001), phone = new string('9', 51) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        var errors = await tooLong.ReadJsonAsync();
        Assert.True(errors.HasError("notes"));
        Assert.True(errors.HasError("phone"));
        using var updated = await PatchAsync(owner, $"{Applications}/{id}", new { notes = "Strong profile", phone = "+41 79 111 11 11" });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var data = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Strong profile", data.GetProperty("notes").GetString());
        Assert.Equal("+41 79 111 11 11", data.GetProperty("phone").GetString());
        using var onlyNotes = await PatchAsync(owner, $"{Applications}/{id}", new { notes = (string?)null });
        var kept = (await onlyNotes.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, kept.GetProperty("notes").ValueKind);
        Assert.Equal("+41 79 111 11 11", kept.GetProperty("phone").GetString());
        using var denied = await PatchAsync(reader, $"{Applications}/{id}", new { notes = "x" });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var unknown = await PatchAsync(owner, $"{Applications}/{Guid.NewGuid()}", new { notes = "x" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var onErased = await PatchAsync(owner, $"{Applications}/{erased}", new { notes = "x" });
        Assert.Equal(HttpStatusCode.Conflict, onErased.StatusCode);

        using var cv = await owner.GetAtAsync($"{Applications}/{id}/cv");
        Assert.Equal(HttpStatusCode.OK, cv.StatusCode);
        Assert.Equal("application/pdf", cv.Content.Headers.ContentType?.MediaType);
        Assert.Equal(PdfBytes(), await cv.Content.ReadAsByteArrayAsync());
        using var readerCv = await reader.GetAtAsync($"{Applications}/{id}/cv");
        Assert.Equal(HttpStatusCode.OK, readerCv.StatusCode);
        using var noCv = await owner.GetAtAsync($"{Applications}/{plainId}/cv");
        Assert.Equal(HttpStatusCode.NotFound, noCv.StatusCode);
        using var erasedCv = await owner.GetAtAsync($"{Applications}/{erased}/cv");
        Assert.Equal(HttpStatusCode.NotFound, erasedCv.StatusCode);
        using var unknownCv = await owner.GetAtAsync($"{Applications}/{Guid.NewGuid()}/cv");
        Assert.Equal(HttpStatusCode.NotFound, unknownCv.StatusCode);

        await SetCvStatusAsync(Guid.Parse(id), "parsed");
        using var reparsed = await owner.PostAsJsonAsync($"{Applications}/{id}/reparse-cv", new { });
        Assert.Equal(HttpStatusCode.OK, reparsed.StatusCode);
        Assert.Equal("pending", (await reparsed.ReadJsonAsync()).GetProperty("data").GetProperty("cv_parse_status").GetString());
        using var reparseNone = await owner.PostAsJsonAsync($"{Applications}/{plainId}/reparse-cv", new { });
        Assert.Equal(HttpStatusCode.NotFound, reparseNone.StatusCode);
        using var reparseErased = await owner.PostAsJsonAsync($"{Applications}/{erased}/reparse-cv", new { });
        Assert.Equal(HttpStatusCode.Conflict, reparseErased.StatusCode);
        using var reparseDenied = await reader.PostAsJsonAsync($"{Applications}/{id}/reparse-cv", new { });
        Assert.Equal(HttpStatusCode.Forbidden, reparseDenied.StatusCode);
    }

    /// <summary>An application moves along the pipeline with a history, rejecting needs a reason and the board order is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_MoveAlongThePipeline()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesMove");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var ada = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Ada", "Lovelace", "ada@move.test", ApplicationStages.Applied));
        var bob = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Bob", "Babbage", "bob@move.test", ApplicationStages.Applied) { Position = 1 });
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });
        await SeedPipelineAsync(world.Tenant, /*lang=json,strict*/ """{"technical_interview":{"enabled":false}}""");
        var path = $"{Applications}/{ada}/move";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        Assert.True((await empty.ReadJsonAsync()).HasError("stage"));
        using var invalid = await owner.PostAsJsonAsync(path, new { stage = "nowhere", board_position = -1, note = new string('n', 2001) });
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "stage", "board_position", "note" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        using var noReason = await owner.PostAsJsonAsync(path, new { stage = "rejected" });
        Assert.True((await noReason.ReadJsonAsync()).HasError("rejection_reason_code"));
        using var badReason = await owner.PostAsJsonAsync(path, new { stage = "rejected", rejection_reason_code = "xx", rejection_note = new string('n', 2001) });
        var badReasonErrors = await badReason.ReadJsonAsync();
        Assert.True(badReasonErrors.HasError("rejection_reason_code"));
        Assert.True(badReasonErrors.HasError("rejection_note"));
        using var hire = await owner.PostAsJsonAsync(path, new { stage = "hired" });
        Assert.Equal(HttpStatusCode.Conflict, hire.StatusCode);
        using var disabled = await owner.PostAsJsonAsync(path, new { stage = "technical_interview" });
        Assert.Equal(HttpStatusCode.Conflict, disabled.StatusCode);
        using var denied = await reader.PostAsJsonAsync(path, new { stage = "hr_screening" });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/move", new { stage = "hr_screening" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var onErased = await owner.PostAsJsonAsync($"{Applications}/{erased}/move", new { stage = "hr_screening" });
        Assert.Equal(HttpStatusCode.Conflict, onErased.StatusCode);

        using var screened = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", note = "Good CV", send_email = false });
        Assert.Equal(HttpStatusCode.OK, screened.StatusCode);
        var screenedData = (await screened.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("hr_screening", screenedData.GetProperty("stage").GetString());
        Assert.Equal(0, screenedData.GetProperty("board_position").GetInt32());
        var step = Assert.Single(screenedData.GetProperty("history").EnumerateArray());
        Assert.Equal("applied", step.GetProperty("from_stage").GetString());
        Assert.Equal("hr_screening", step.GetProperty("to_stage").GetString());
        Assert.Equal("Good CV", step.GetProperty("note").GetString());

        using var bobScreened = await owner.PostAsJsonAsync($"{Applications}/{bob}/move", new { stage = "hr_screening" });
        Assert.Equal(1, (await bobScreened.ReadJsonAsync()).GetProperty("data").GetProperty("board_position").GetInt32());
        using var reordered = await owner.PostAsJsonAsync($"{Applications}/{bob}/move", new { stage = "hr_screening", board_position = 0 });
        Assert.Equal(0, (await reordered.ReadJsonAsync()).GetProperty("data").GetProperty("board_position").GetInt32());
        using var adaShown = await owner.GetAtAsync($"{Applications}/{ada}");
        Assert.Equal(1, (await adaShown.ReadJsonAsync()).GetProperty("data").GetProperty("board_position").GetInt32());
        using var clamped = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", board_position = 99 });
        Assert.Equal(1, (await clamped.ReadJsonAsync()).GetProperty("data").GetProperty("board_position").GetInt32());

        using var rejected = await owner.PostAsJsonAsync(path, new { stage = "rejected", rejection_reason_code = "no_show", rejection_note = "Did not come" });
        var rejectedData = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", rejectedData.GetProperty("stage").GetString());
        Assert.Equal("no_show", rejectedData.GetProperty("rejection").GetProperty("reason_code").GetString());
        Assert.Equal("Did not come", rejectedData.GetProperty("rejection").GetProperty("note").GetString());
        using var fromRejected = await owner.PostAsJsonAsync(path, new { stage = "hr_screening" });
        Assert.Equal(HttpStatusCode.Conflict, fromRejected.StatusCode);
        using var reopened = await owner.PostAsJsonAsync(path, new { stage = "applied" });
        var reopenedData = (await reopened.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("applied", reopenedData.GetProperty("stage").GetString());
        Assert.Equal(JsonValueKind.Null, reopenedData.GetProperty("rejection").ValueKind);
        Assert.Equal(4, reopenedData.GetProperty("history").GetArrayLength());
    }

    /// <summary>The consent is extended for 6 or 12 months, and erasing a candidate removes the personal data but not a hired candidate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consent_IsExtended_AndCandidatesAreAnonymized()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesConsent");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var live = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Ada", "Lovelace", "ada@consent.test", ApplicationStages.Applied) { ConsentExpiresInDays = 3 });
        var expired = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Old", "Timer", "old@consent.test", ApplicationStages.Applied) { ConsentExpiresInDays = -1 });
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });
        var hired = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Hired", "Person", "hired@consent.test", ApplicationStages.Hired) { HiredEmployee = Guid.NewGuid() });
        using var created = await owner.PostAsync(new Uri(Applications, UriKind.Relative), Form(opening, "Eve", "Erase", "eve@consent.test", cv: PdfBytes()));
        var victim = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        using var noted = await PatchAsync(owner, $"{Applications}/{victim}", new { notes = "Private note", phone = "123" });
        Assert.Equal(HttpStatusCode.OK, noted.StatusCode);
        using var moved = await owner.PostAsJsonAsync($"{Applications}/{victim}/move", new { stage = "rejected", rejection_reason_code = "other", rejection_note = "Secret", note = "History note" });
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);

        using var empty = await owner.PostAsJsonAsync($"{Applications}/{live}/extend-consent", new { });
        Assert.True((await empty.ReadJsonAsync()).HasError("months"));
        using var invalid = await owner.PostAsJsonAsync($"{Applications}/{live}/extend-consent", new { months = 7 });
        Assert.True((await invalid.ReadJsonAsync()).HasError("months"));
        using var wrongType = await owner.PostAsJsonAsync($"{Applications}/{live}/extend-consent", new { months = "many" });
        Assert.True((await wrongType.ReadJsonAsync()).HasError("months"));
        using var denied = await reader.PostAsJsonAsync($"{Applications}/{live}/extend-consent", new { months = 6 });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var extended = await owner.PostAsJsonAsync($"{Applications}/{live}/extend-consent", new { months = 12 });
        Assert.Equal(HttpStatusCode.OK, extended.StatusCode);
        var consent = (await extended.ReadJsonAsync()).GetProperty("data").GetProperty("consent");
        Assert.True(consent.GetProperty("expires_at").GetDateTime() > DateTime.UtcNow.AddMonths(11));
        Assert.NotEqual(JsonValueKind.Null, consent.GetProperty("extended_at").ValueKind);
        using var lapsed = await owner.PostAsJsonAsync($"{Applications}/{expired}/extend-consent", new { months = 6 });
        Assert.Equal(HttpStatusCode.Conflict, lapsed.StatusCode);
        using var onErased = await owner.PostAsJsonAsync($"{Applications}/{erased}/extend-consent", new { months = 6 });
        Assert.Equal(HttpStatusCode.Conflict, onErased.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/extend-consent", new { months = 6 });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var anonymizeDenied = await reader.PostAsJsonAsync($"{Applications}/{victim}/anonymize", new { });
        Assert.Equal(HttpStatusCode.Forbidden, anonymizeDenied.StatusCode);
        using var anonymized = await owner.PostAsJsonAsync($"{Applications}/{victim}/anonymize", new { });
        Assert.Equal(HttpStatusCode.OK, anonymized.StatusCode);
        var data = (await anonymized.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("is_anonymized").GetBoolean());
        Assert.Equal("Anonymized", data.GetProperty("first_name").GetString());
        Assert.Equal("Candidate", data.GetProperty("last_name").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("email").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("phone").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("cv").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("rejection").GetProperty("note").ValueKind);
        Assert.All(data.GetProperty("history").EnumerateArray(), x => Assert.Equal(JsonValueKind.Null, x.GetProperty("note").ValueKind));
        var stored = await StoredAsync(Guid.Parse(victim));
        Assert.Null(stored.CvStorageKey);
        Assert.NotNull(stored.AnonymizedAt);
        using var cv = await owner.GetAtAsync($"{Applications}/{victim}/cv");
        Assert.Equal(HttpStatusCode.NotFound, cv.StatusCode);
        using var again = await owner.PostAsJsonAsync($"{Applications}/{victim}/anonymize", new { });
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var onHired = await owner.PostAsJsonAsync($"{Applications}/{hired}/anonymize", new { });
        Assert.Equal(HttpStatusCode.Conflict, onHired.StatusCode);
        using var missing = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/anonymize", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>Interviewers submit one scorecard per stage, which is validated, averaged and cleared when the candidate is erased.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Scorecards_AreSubmittedPerStage()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesScorecards");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var ada = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Ada", "Lovelace", "ada@score.test", ApplicationStages.HrScreening));
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });
        var path = $"{Applications}/{ada}/scorecards";

        using var none = await owner.GetAtAsync(path);
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var empty = await owner.PostAsJsonAsync(path, new { });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "stage", "criteria_scores", "recommendation" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        using var invalid = await owner.PostAsJsonAsync(
            path,
            new
            {
                stage = "applied",
                recommendation = "maybe",
                notes = new string('n', 20_001),
                criteria_scores = new object[] { new { criterion = string.Empty, score = 6, comment = new string('c', 2001) }, new { criterion = "Fit", score = "high" } },
            });
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "stage", "recommendation", "notes", "criteria_scores.0.criterion", "criteria_scores.0.score", "criteria_scores.0.comment", "criteria_scores.1.score" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        using var noCriteria = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", recommendation = "hire", criteria_scores = Array.Empty<object>() });
        Assert.True((await noCriteria.ReadJsonAsync()).HasError("criteria_scores"));
        using var nullCriteria = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", recommendation = "hire", criteria_scores = (object?)null });
        Assert.True((await nullCriteria.ReadJsonAsync()).HasError("criteria_scores"));
        using var tooMany = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", recommendation = "hire", criteria_scores = Enumerable.Range(0, 31).Select(x => new { criterion = "C" + x.ToString(CultureInfo.InvariantCulture), score = 3 }).ToArray() });
        Assert.True((await tooMany.ReadJsonAsync()).HasError("criteria_scores"));
        using var notArray = await owner.PostAsJsonAsync(path, new { stage = "hr_screening", recommendation = "hire", criteria_scores = "x" });
        Assert.True((await notArray.ReadJsonAsync()).HasError("criteria_scores"));
        using var denied = await reader.PostAsJsonAsync(path, new { stage = "hr_screening", recommendation = "hire", criteria_scores = new[] { new { criterion = "Fit", score = 3 } } });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/scorecards", new { stage = "hr_screening", recommendation = "hire", criteria_scores = new[] { new { criterion = "Fit", score = 3 } } });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var onErased = await owner.PostAsJsonAsync($"{Applications}/{erased}/scorecards", new { stage = "hr_screening", recommendation = "hire", criteria_scores = new[] { new { criterion = "Fit", score = 3 } } });
        Assert.Equal(HttpStatusCode.Conflict, onErased.StatusCode);

        using var created = await owner.PostAsJsonAsync(
            path,
            new
            {
                stage = "technical_interview",
                recommendation = "hire",
                notes = "Solid",
                interviewed_at = "2027-01-15T10:00:00Z",
                criteria_scores = new object[] { new { criterion = " Coding ", score = 4, comment = "Clean" }, new { criterion = "Design", score = 5 } },
            });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var first = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4.5m, first.GetProperty("overall_score").GetDecimal());
        Assert.Equal("Coding", first.GetProperty("criteria_scores")[0].GetProperty("criterion").GetString());
        Assert.Equal("Clean", first.GetProperty("criteria_scores")[0].GetProperty("comment").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("criteria_scores")[1].GetProperty("comment").ValueKind);
        Assert.Equal("technical_interview", first.GetProperty("stage").GetString());
        Assert.Equal(ada.ToString(), first.GetProperty("application_id").GetString());
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("interviewer_user_id").ValueKind);

        using var replaced = await owner.PostAsJsonAsync(path, new { stage = "technical_interview", recommendation = "strong_hire", criteria_scores = new[] { new { criterion = "Coding", score = 2 } } });
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        var replacedData = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(first.GetProperty("id").GetString(), replacedData.GetProperty("id").GetString());
        Assert.Equal(2m, replacedData.GetProperty("overall_score").GetDecimal());
        Assert.Equal("strong_hire", replacedData.GetProperty("recommendation").GetString());
        Assert.Equal(JsonValueKind.Null, replacedData.GetProperty("notes").ValueKind);
        using var manager = await owner.PostAsJsonAsync(path, new { stage = "manager_interview", recommendation = "no_hire", notes = "Doubts", criteria_scores = new[] { new { criterion = "Vision", score = 4, comment = "Private" } } });
        Assert.Equal(HttpStatusCode.Created, manager.StatusCode);

        using var listed = await reader.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(["technical_interview", "manager_interview"], [.. rows.EnumerateArray().Select(x => x.GetProperty("stage").GetString()!)]);
        using var card = await owner.GetAtAsync($"{Applications}/{ada}");
        var cardData = (await card.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, cardData.GetProperty("scorecards_count").GetInt32());
        Assert.Equal(3m, cardData.GetProperty("average_score").GetDecimal());
        using var missing = await owner.GetAtAsync($"{Applications}/{Guid.NewGuid()}/scorecards");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var anonymized = await owner.PostAsJsonAsync($"{Applications}/{ada}/anonymize", new { });
        Assert.Equal(HttpStatusCode.OK, anonymized.StatusCode);
        using var cleared = await owner.GetAtAsync(path);
        foreach (var row in (await cleared.ReadJsonAsync()).GetProperty("data").EnumerateArray())
        {
            Assert.Equal(JsonValueKind.Null, row.GetProperty("notes").ValueKind);
            Assert.All(row.GetProperty("criteria_scores").EnumerateArray(), x => Assert.Equal(JsonValueKind.Null, x.GetProperty("comment").ValueKind));
        }
    }

    /// <summary>A job offer is written once, moves the application to the offer stage and can be declined.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Offers_AreWritten_AndDeclined()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesOffers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var ada = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Ada", "Lovelace", "ada@offer.test", ApplicationStages.HrScreening));
        var drafted = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Dan", "Draft", "dan@offer.test", ApplicationStages.Applied));
        var rejected = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Rex", "Rejected", "rex@offer.test", ApplicationStages.Rejected));
        var hired = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Hal", "Hired", "hal@offer.test", ApplicationStages.Hired));
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });
        var path = $"{Applications}/{ada}/offer";

        using var none = await owner.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await none.ReadJsonAsync()).GetProperty("data").ValueKind);
        using var empty = await owner.PostAsJsonAsync(path, new { });
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("proposed_salary"));
        Assert.True(emptyErrors.HasError("start_date"));
        using var invalid = await owner.PostAsJsonAsync(
            path,
            new { proposed_salary = -1, currency = "USD", start_date = "soon", employment_type = "forever", contract_type = "forever", weekly_hours = 61, probation_months = 13, valid_until = "later", send = "maybe" });
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "proposed_salary", "currency", "start_date", "employment_type", "contract_type", "weekly_hours", "probation_months", "valid_until", "send" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        using var denied = await reader.PostAsJsonAsync(path, new { proposed_salary = 1000, start_date = "2027-03-01" });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/offer", new { proposed_salary = 1000, start_date = "2027-03-01" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        foreach (var blocked in new[] { rejected, hired, erased })
        {
            using var refused = await owner.PostAsJsonAsync($"{Applications}/{blocked}/offer", new { proposed_salary = 1000, start_date = "2027-03-01" });
            Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        }

        using var created = await owner.PostAsJsonAsync(path, new { proposed_salary = 85000.456m, currency = "CHF", start_date = "2027-03-01", valid_until = "2027-02-01", probation_months = 6 });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var offer = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("sent", offer.GetProperty("status").GetString());
        Assert.Equal("pending", offer.GetProperty("signature_status").GetString());
        Assert.Equal("manual", offer.GetProperty("signature_provider").GetString());
        Assert.Equal(85000.46m, offer.GetProperty("proposed_salary").GetDecimal());
        Assert.Equal("CHF", offer.GetProperty("currency").GetString());
        Assert.Equal("2027-03-01", offer.GetProperty("start_date").GetString());
        Assert.Equal("full_time", offer.GetProperty("employment_type").GetString());
        Assert.Equal("permanent", offer.GetProperty("contract_type").GetString());
        Assert.Equal(40m, offer.GetProperty("weekly_hours").GetDecimal());
        Assert.Equal(6, offer.GetProperty("probation_months").GetInt32());
        Assert.NotEqual(JsonValueKind.Null, offer.GetProperty("sent_at").ValueKind);
        Assert.Contains("Dear Ada Lovelace,", offer.GetProperty("rendered_body").GetString(), StringComparison.Ordinal);
        Assert.Contains("Seeded", offer.GetProperty("rendered_body").GetString(), StringComparison.Ordinal);
        using var shown = await owner.GetAtAsync($"{Applications}/{ada}");
        var application = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("offer_extended", application.GetProperty("stage").GetString());
        Assert.Equal(offer.GetProperty("id").GetString(), application.GetProperty("offer").GetProperty("id").GetString());
        Assert.Equal("hr_screening", application.GetProperty("history")[0].GetProperty("from_stage").GetString());
        using var second = await owner.PostAsJsonAsync(path, new { proposed_salary = 1000, start_date = "2027-03-01" });
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        using var current = await reader.GetAtAsync(path);
        Assert.Equal(offer.GetProperty("id").GetString(), (await current.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());

        var offerId = offer.GetProperty("id").GetString();
        using var tooLong = await owner.PostAsJsonAsync($"{Base}/offers/{offerId}/decline", new { note = new string('n', 2001) });
        Assert.True((await tooLong.ReadJsonAsync()).HasError("note"));
        using var declineDenied = await reader.PostAsJsonAsync($"{Base}/offers/{offerId}/decline", new { });
        Assert.Equal(HttpStatusCode.Forbidden, declineDenied.StatusCode);
        using var declineUnknown = await owner.PostAsJsonAsync($"{Base}/offers/{Guid.NewGuid()}/decline", new { });
        Assert.Equal(HttpStatusCode.NotFound, declineUnknown.StatusCode);
        using var declined = await owner.PostAsJsonAsync($"{Base}/offers/{offerId}/decline", new { note = "Too low" });
        Assert.Equal(HttpStatusCode.OK, declined.StatusCode);
        var declinedData = (await declined.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("declined", declinedData.GetProperty("status").GetString());
        Assert.Equal("declined", declinedData.GetProperty("signature_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, declinedData.GetProperty("declined_at").ValueKind);
        using var again = await owner.PostAsync(new Uri($"{Base}/offers/{offerId}/decline", UriKind.Relative), content: null);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var signAfter = await owner.PostAsJsonAsync($"{Base}/offers/{offerId}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, signAfter.StatusCode);
        using var renewed = await owner.PostAsJsonAsync(path, new { proposed_salary = 90000, start_date = "2027-04-01" });
        Assert.Equal(HttpStatusCode.Created, renewed.StatusCode);

        using var draft = await owner.PostAsJsonAsync($"{Applications}/{drafted}/offer", new { proposed_salary = 70000, start_date = "2027-03-01", send = false, employment_type = "part_time", contract_type = "fixed_term", weekly_hours = 20 });
        var draftData = (await draft.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("draft", draftData.GetProperty("status").GetString());
        Assert.Equal("not_requested", draftData.GetProperty("signature_status").GetString());
        Assert.Equal(JsonValueKind.Null, draftData.GetProperty("sent_at").ValueKind);
        Assert.Equal("part_time", draftData.GetProperty("employment_type").GetString());
        var draftId = draftData.GetProperty("id").GetString();
        using var signed = await owner.PostAsJsonAsync($"{Base}/offers/{draftId}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        using var declineSigned = await owner.PostAsJsonAsync($"{Base}/offers/{draftId}/decline", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, declineSigned.StatusCode);
        Assert.True((await declineSigned.ReadJsonAsync()).HasError("offer"));
    }

    /// <summary>A candidate with a signed offer is hired through the employee hire, and the opening counts the hire.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Candidates_AreHired_FromTheSignedOffer()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesHire");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published);
        var soloOpening = await SeedOpeningAsync(world.Tenant, refs.Solo, JobOpeningStatuses.Published);
        _ = await SeedOpeningAsync(world.Tenant, refs.Solo, JobOpeningStatuses.Published);
        var ada = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Ada", "Lovelace", "ada@hire.test", ApplicationStages.ManagerInterview) { Phone = "+41 79 222 22 22" });
        var late = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Lee", "Late", "lee@hire.test", ApplicationStages.OfferExtended));
        var noSeat = await SeedCandidateAsync(world.Tenant, new CandidateSeed(soloOpening, "Nina", "NoSeat", "nina@hire.test", ApplicationStages.OfferExtended));
        var rejected = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Rex", "Rejected", "rex@hire.test", ApplicationStages.Rejected));
        var erased = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Anonymized", "Candidate", null, ApplicationStages.Applied) { Anonymized = true });
        await SeedOfferAsync(world.Tenant, late, OfferStatuses.SignedByCandidate);
        await SeedOfferAsync(world.Tenant, noSeat, OfferStatuses.SignedByCandidate);
        await SeedOfferAsync(world.Tenant, rejected, OfferStatuses.SignedByCandidate);
        await SeedTemplateAsync(world.Tenant);
        var path = $"{Applications}/{ada}/hire";

        using var unsigned = await owner.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.Conflict, unsigned.StatusCode);
        using var offered = await owner.PostAsJsonAsync($"{Applications}/{ada}/offer", new { proposed_salary = 78000, currency = "EUR", start_date = "2027-03-01", employment_type = "part_time", contract_type = "fixed_term", weekly_hours = 24, probation_months = 2 });
        var offerId = (await offered.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var stillUnsigned = await owner.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.Conflict, stillUnsigned.StatusCode);
        using var signed = await owner.PostAsJsonAsync($"{Base}/offers/{offerId}/mark-signed", new { });
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);

        using var invalid = await owner.PostAsJsonAsync(path, new { hire_date = "soon", work_email = "not-an-email", manager_id = Guid.NewGuid(), start_onboarding = "maybe" });
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "hire_date", "work_email", "manager_id", "start_onboarding" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        using var denied = await reader.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/hire", new { });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        foreach (var blocked in new[] { rejected, erased, noSeat })
        {
            using var refused = await owner.PostAsJsonAsync($"{Applications}/{blocked}/hire", new { });
            Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        }

        using var hiredResponse = await owner.PostAsJsonAsync(path, new { hire_date = "2027-04-01", work_email = "ada@company.test" });
        Assert.Equal(HttpStatusCode.Created, hiredResponse.StatusCode);
        var data = (await hiredResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("hired", data.GetProperty("application").GetProperty("stage").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("application").GetProperty("hired_employee_id").ValueKind);
        Assert.StartsWith("EMP-", data.GetProperty("employee").GetProperty("employee_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Ada Lovelace", data.GetProperty("employee").GetProperty("full_name").GetString());
        Assert.Equal("2027-04-01", data.GetProperty("employee").GetProperty("hire_date").GetString());
        Assert.Equal(1, data.GetProperty("job_opening").GetProperty("hires_count").GetInt32());
        Assert.Equal("closed_filled", data.GetProperty("job_opening").GetProperty("status").GetString());
        Assert.Equal("started", data.GetProperty("onboarding").GetProperty("status").GetString());
        Assert.Equal(2, data.GetProperty("onboarding").GetProperty("tasks_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("application").GetProperty("consent").GetProperty("expires_at").ValueKind);

        var employee = await StoredEmployeeAsync(Guid.Parse(data.GetProperty("employee").GetProperty("id").GetString()!));
        Assert.Equal("ada@company.test", employee.WorkEmail);
        Assert.Equal(78000m, employee.BaseAnnualSalary);
        Assert.Equal("EUR", employee.Currency);
        Assert.Equal(refs.Position, employee.PositionId);
        Assert.Equal(refs.Department, employee.DepartmentId);
        Assert.Equal("part_time", employee.EmploymentType);
        Assert.NotNull(employee.PersonalEmail);
        Assert.NotEqual("ada@hire.test", employee.PersonalEmail);

        using var again = await owner.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var closed = await owner.PostAsJsonAsync($"{Applications}/{late}/hire", new { });
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
        using var movedAway = await owner.PostAsJsonAsync(path.Replace("/hire", "/move", StringComparison.Ordinal), new { stage = "applied" });
        Assert.Equal(HttpStatusCode.Conflict, movedAway.StatusCode);
        using var board = await owner.GetAtAsync($"{Base}/job-openings/{opening}/board");
        Assert.Equal(HttpStatusCode.OK, board.StatusCode);
    }

    /// <summary>A hire without the onboarding checklist and without a template still succeeds.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Hiring_CanSkipTheOnboarding()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrCandidatesHireSkip");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var opening = await SeedOpeningAsync(world.Tenant, refs.Position, JobOpeningStatuses.Published, openings: 2);
        var skip = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Sam", "Skip", "sam@skip.test", ApplicationStages.OfferExtended));
        var none = await SeedCandidateAsync(world.Tenant, new CandidateSeed(opening, "Nora", "None", "nora@skip.test", ApplicationStages.OfferExtended));
        await SeedOfferAsync(world.Tenant, skip, OfferStatuses.SignedByCandidate);
        await SeedOfferAsync(world.Tenant, none, OfferStatuses.SignedByCandidate);

        using var withoutTemplate = await owner.PostAsJsonAsync($"{Applications}/{none}/hire", new { });
        Assert.Equal(HttpStatusCode.Created, withoutTemplate.StatusCode);
        var withoutData = (await withoutTemplate.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("not_available", withoutData.GetProperty("onboarding").GetProperty("status").GetString());
        Assert.Equal("published", withoutData.GetProperty("job_opening").GetProperty("status").GetString());
        await SeedTemplateAsync(world.Tenant);
        using var skipped = await owner.PostAsJsonAsync($"{Applications}/{skip}/hire", new { start_onboarding = false, work_email = "sam@company.test" });
        Assert.Equal(HttpStatusCode.Created, skipped.StatusCode);
        var skippedData = (await skipped.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("not_available", skippedData.GetProperty("onboarding").GetProperty("status").GetString());
        Assert.Equal("closed_filled", skippedData.GetProperty("job_opening").GetProperty("status").GetString());
    }

    private static MultipartFormDataContent Form(Guid opening, string first, string last, string email, byte[]? cv = null, string cvName = "cv.pdf")
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(opening.ToString()), "job_opening_id" },
            { new StringContent(first), "first_name" },
            { new StringContent(last), "last_name" },
            { new StringContent(email), "email" },
        };
        if (cv is not null)
        {
            form.Add(new ByteArrayContent(cv), "cv", cvName);
        }

        return form;
    }

    private static byte[] PdfBytes() => [.. "%PDF-1.4 sample"u8];

    private static Task<HttpResponseMessage> PatchAsync(HttpClient client, string path, object body) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Patch, new Uri(path, UriKind.Relative)) { Content = JsonContent.Create(body) });

    private Task<Guid> SeedOpeningAsync(Guid tenant, Guid position, string status, int openings = 1) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var opening = new JobOpening
            {
                Reference = "JOB-SEED-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                PositionId = position,
                LocationSite = "Seeded site",
                OpeningsCount = openings,
                Status = status,
                PublishedLanguages = """["en"]""",
                Translations = /*lang=json,strict*/ """{"en":{"title":"Seeded","description":"Seeded text"}}""",
            };
            opening.AssignTenant(tenant);
            db.Add(opening);
            await db.SaveChangesAsync();
            return opening.Id;
        });

    private async Task<Guid> SeedCandidateAsync(Guid tenant, CandidateSeed seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
        string? Protect(string? value) => value is null || seed.Anonymized ? value : protector.Protect(value);
        return await factory.InGlobalScopeAsync(async db =>
        {
            var application = new CandidateApplication
            {
                Reference = "APP-SEED-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                JobOpeningId = seed.Opening,
                FirstName = Protect(seed.First)!,
                LastName = Protect(seed.Last)!,
                Email = Protect(seed.Email),
                Phone = Protect(seed.Phone),
                Stage = seed.Stage,
                BoardPosition = seed.Position,
                PrivacyConsentExpiresAt = seed.ConsentExpiresInDays is { } days ? DateTime.UtcNow.AddDays(days) : null,
                AnonymizedAt = seed.Anonymized ? DateTime.UtcNow : null,
                HiredEmployeeId = seed.HiredEmployee,
            };
            application.AssignTenant(tenant);
            db.Add(application);
            await db.SaveChangesAsync();
            return application.Id;
        });
    }

    private Task SeedOfferAsync(Guid tenant, Guid application, string status) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var offer = new JobOffer
            {
                ApplicationId = application,
                ProposedSalary = 60000m,
                Currency = "CHF",
                StartDate = new DateOnly(2027, 5, 1),
                WeeklyHours = 40m,
                ProbationMonths = 3,
                Status = status,
                SignedAt = DateTime.UtcNow,
            };
            offer.AssignTenant(tenant);
            db.Add(offer);
            await db.SaveChangesAsync();
            return offer.Id;
        });

    private Task SeedTemplateAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var template = new OnboardingTemplate { Name = "Welcome", Tasks = /*lang=json,strict*/ """[{"title":"Laptop","due_after_days":2},{"title":"Badge","due_after_days":0}]""" };
            template.AssignTenant(tenant);
            db.Add(template);
            await db.SaveChangesAsync();
            return template.Id;
        });

    private Task SeedPipelineAsync(Guid tenant, string pipeline) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var settings = new RecruitingCareersSettings { Pipeline = pipeline };
            settings.AssignTenant(tenant);
            db.Add(settings);
            await db.SaveChangesAsync();
            return settings.Id;
        });

    private Task SetCvStatusAsync(Guid id, string status) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<CandidateApplication>().IgnoreQueryFilters().SingleAsync(x => x.Id == id);
            row.CvParseStatus = status;
            await db.SaveChangesAsync();
            return id;
        });

    private Task<CandidateApplication> StoredAsync(Guid id) =>
        factory.InGlobalScopeAsync(db => db.Set<CandidateApplication>().IgnoreQueryFilters().SingleAsync(x => x.Id == id));

    private Task<Employee> StoredEmployeeAsync(Guid id) =>
        factory.InGlobalScopeAsync(db => db.Set<Employee>().IgnoreQueryFilters().SingleAsync(x => x.Id == id));

    private Task<References> SeedReferencesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "ATS", Name = "Talent" };
            var position = new Position { Code = "POS-A", Title = "Engineer", HeadcountBudget = 3, DepartmentId = department.Id };
            var solo = new Position { Code = "POS-S", Title = "Solo", HeadcountBudget = 1 };
            department.AssignTenant(tenant);
            position.AssignTenant(tenant);
            solo.AssignTenant(tenant);
            db.AddRange(department, position, solo);
            await db.SaveChangesAsync();
            return new References(department.Id, position.Id, solo.Id);
        });

    private sealed record References(Guid Department, Guid Position, Guid Solo);

    private sealed record CandidateSeed(Guid Opening, string First, string Last, string? Email, string Stage)
    {
        public string? Phone { get; init; }

        public int Position { get; init; }

        public int? ConsentExpiresInDays { get; init; }

        public bool Anonymized { get; init; }

        public Guid? HiredEmployee { get; init; }
    }
}
