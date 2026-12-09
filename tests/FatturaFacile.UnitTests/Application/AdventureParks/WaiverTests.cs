// <copyright file="WaiverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class WaiverTests
{
    private const string Signature = "data:image/png;base64,iVBORw0KGgo=";

    [Fact]
    public async Task Access_OpensTheTicketOfAnyTenantAndSwitchesToIt()
    {
        var harness = new AdventureParksHarness();
        var (ticket, tenant) = Open(harness, 2);

        var opened = await harness.Access.OpenAsync("  " + ticket.PublicToken + " ", default);

        Assert.Equal(ticket.Id, opened.Id);
        harness.Tenants.Verify(t => t.SetTenant(tenant.Id), Times.Once);
    }

    [Fact]
    public async Task Access_RefusesAnUnknownTokenAndATicketWhoseCompanyIsGone()
    {
        var harness = new AdventureParksHarness();
        var (ticket, tenant) = Open(harness, 2);
        harness.TenantRecords.Items.Remove(tenant);

        foreach (var token in new[] { null, string.Empty, "   ", "nope", ticket.PublicToken })
        {
            var refusal = await Assert.ThrowsAsync<EntityNotFoundException>(() => harness.Access.OpenAsync(token, default));
            Assert.Equal(AdventureParksErrors.TicketNotFound, refusal.Code);
        }
    }

    [Theory]
    [InlineData("de", "de")]
    [InlineData("FR", "fr")]
    [InlineData("en", "en")]
    [InlineData("it", "it")]
    [InlineData("es", "it")]
    public void Locales_ResolveToASupportedLanguage(string requested, string expected) =>
        Assert.Equal(expected, WaiverLocales.Resolve(requested));

    [Fact]
    public void Locales_FallBackToTheLanguageOfTheRequest()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("de-CH");
            Assert.Equal("de", WaiverLocales.Resolve(null));
            CultureInfo.CurrentUICulture = new CultureInfo("ja-JP");
            Assert.Equal("it", WaiverLocales.Resolve(null));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task Page_ShowsTheTicketTheTextInTheLocaleAndTheSizeTable()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 3);
        _ = harness.AddTemplate("it", "Titolo");
        _ = harness.AddTemplate("de", "Titel");
        _ = harness.AddTemplate("de", "Eigener Titel", own: true);

        var page = await Page(harness).Handle(new GetWaiverPageQuery(ticket.PublicToken, "de"), default);

        Assert.Equal(ticket.BookingCode, page.Ticket.BookingCode);
        Assert.Equal(3, page.Ticket.Headcount);
        Assert.False(page.IsSigned);
        Assert.Equal("de", page.Waiver.Locale);
        Assert.Equal("v1", page.Waiver.VersionId);
        Assert.Equal("Eigener Titel", page.Waiver.Template.Title);
        Assert.Equal(AdventureParksDefaults.SizeTable.Count, page.SizeTable.Count);
        Assert.Equal(ticket.PublicToken, page.QrPayload);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Page(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Page_FallsBackToEnglishThenItalianThenWhateverExists_AndKnowsASignedWaiver()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 1);
        harness.Waivers.Items.Add(new SafetyWaiver(ticket.Id, "Mario", Signature, "v1", DateTime.UtcNow));

        var none = await Page(harness).Handle(new GetWaiverPageQuery(ticket.PublicToken, "fr"), default);
        _ = harness.AddTemplate("it", "Titolo");
        _ = harness.AddTemplate("fr", "Titre", version: "v9");
        var italian = await Page(harness).Handle(new GetWaiverPageQuery(ticket.PublicToken, "fr"), default);
        _ = harness.AddTemplate("en", "Title");
        var english = await Page(harness).Handle(new GetWaiverPageQuery(ticket.PublicToken, "fr"), default);

        Assert.True(none.IsSigned);
        Assert.Equal(("fr", string.Empty), (none.Waiver.Locale, none.Waiver.Template.Title));
        Assert.Equal(("it", "Titolo"), (italian.Waiver.Locale, italian.Waiver.Template.Title));
        Assert.Equal(("en", "Title"), (english.Waiver.Locale, english.Waiver.Template.Title));
    }

    [Fact]
    public async Task Page_ReadsTheOnlyTextOfAnotherLanguageWhenNeitherEnglishNorItalianExist()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 1);
        _ = harness.AddTemplate("fr", "Titre");

        var page = await Page(harness).Handle(new GetWaiverPageQuery(ticket.PublicToken, "de"), default);

        Assert.Equal("fr", page.Waiver.Locale);
        Assert.Equal("Titre", page.Waiver.Template.Title);
    }

    [Fact]
    public async Task SizeRecommendation_PicksTheSizeOfTheMeasures()
    {
        var handler = new GetSizeRecommendationQueryHandler();

        Assert.Equal(PpeSizes.Adult, (await handler.Handle(new GetSizeRecommendationQuery("178", "75"), default)).Size);
        Assert.Equal(PpeSizes.Junior, (await handler.Handle(new GetSizeRecommendationQuery("125", "28"), default)).Size);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task SizeRecommendationValidator_ChecksTheMeasures()
    {
        var validator = new GetSizeRecommendationQueryValidator();

        Assert.True((await validator.ValidateAsync(new GetSizeRecommendationQuery("40", "300"))).IsValid);
        Assert.Equal(["height_cm", "weight_kg"], await WorkshopTests.FailuresAsync(validator, new GetSizeRecommendationQuery(null, " ")));
        Assert.Equal(["height_cm", "weight_kg"], await WorkshopTests.FailuresAsync(validator, new GetSizeRecommendationQuery("tall", "heavy")));
        Assert.Equal(["height_cm", "weight_kg"], await WorkshopTests.FailuresAsync(validator, new GetSizeRecommendationQuery("251", "4")));
    }

    [Fact]
    public async Task Sign_StoresTheParticipantsTheWaiverAndMovesTheTicket()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 2, (PpeSizes.Adult, 1), (PpeSizes.Junior, 1));

        var signed = await Signer(harness).Handle(Command(ticket.PublicToken) with { UserAgent = new string('u', 600), Locale = "de" }, default);

        Assert.True(signed.IsSigned);
        Assert.Equal(ticket.PublicToken, signed.QrPayload);
        Assert.Equal(2, signed.Participants.Count);
        Assert.Equal(TicketStatuses.WaiverSigned, ticket.Status);
        var stored = Assert.Single(harness.Waivers.Added);
        Assert.Equal(("Mario Rossi", "de", true, 500), (stored.SignerFullName, stored.Locale, stored.AcceptedRules, stored.UserAgent!.Length));
        Assert.Equal(new[] { PpeSizes.Adult, PpeSizes.Junior }, harness.Participants.Added.Select(p => p.Size));
        Assert.Equal([true, false], harness.Participants.Added.Select(p => p.IsSigner));
        Assert.Equal([false, true], harness.Participants.Added.Select(p => p.IsMinor));
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Signer(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Sign_KeepsAShortUserAgentAndAnUnsupportedLocaleBecomesItalian()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 1, (PpeSizes.Adult, 1));

        _ = await Signer(harness).Handle(Command(ticket.PublicToken, minors: 0) with { UserAgent = "agent", Locale = null }, default);

        var stored = Assert.Single(harness.Waivers.Added);
        Assert.Equal(("agent", "it"), (stored.UserAgent, stored.Locale));
    }

    [Fact]
    public async Task Sign_RefusesAWrongHeadcountASecondSignatureAndAnUnknownLink()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _) = Open(harness, 3, (PpeSizes.Adult, 3));

        var mismatch = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Signer(harness).Handle(Command(ticket.PublicToken), default));
        Assert.Equal("headcount_mismatch", mismatch.Code);
        Assert.Equal(TicketStatuses.Booked, ticket.Status);
        Assert.Empty(harness.Waivers.Added);

        _ = await Signer(harness).Handle(Command(ticket.PublicToken, minors: 2), default);
        var again = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Signer(harness).Handle(Command(ticket.PublicToken, minors: 2), default));
        Assert.Equal(AdventureParksErrors.WaiverAlreadySigned, again.Code);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Signer(harness).Handle(Command("unknown"), default));
    }

    [Fact]
    public async Task SignValidator_AcceptsACompleteRequest()
    {
        var validator = new SignWaiverCommandValidator(new AdventureParksHarness().Clock.Object);

        Assert.True((await validator.ValidateAsync(Command("t", minors: 2))).IsValid);
        Assert.True((await validator.ValidateAsync(Command("t") with { SignatureData = "data:image/jpeg;base64,/9j/4AAQ", Locale = string.Empty, Minors = null })).IsValid);
        Assert.Throws<ArgumentNullException>(() => new SignWaiverCommandValidator(null!));
    }

    [Fact]
    public async Task SignValidator_ReportsEveryMissingField()
    {
        var validator = new SignWaiverCommandValidator(new AdventureParksHarness().Clock.Object);

        Assert.Equal(
            ["accepted_rules", "signature_data", "signer"],
            await WorkshopTests.FailuresAsync(validator, new SignWaiverCommand()));
        Assert.Equal(
            ["signer.email", "signer.fiscal_code", "signer.full_name", "signer.height_cm", "signer.phone", "signer.weight_kg"],
            await WorkshopTests.FailuresAsync(validator, Command("t") with { Signer = new WaiverSignerInput(null, null, null, null, null, null, null) }));
        Assert.Equal(
            ["minors.0.birth_date", "minors.0.full_name", "minors.0.height_cm", "minors.0.weight_kg"],
            await WorkshopTests.FailuresAsync(validator, Command("t") with { Minors = [new WaiverMinorInput(null, null, null, null)] }));
    }

    [Fact]
    public async Task SignValidator_ReportsEveryInvalidValue()
    {
        var validator = new SignWaiverCommandValidator(new AdventureParksHarness().Clock.Object);
        var today = AdventureParksHarness.Today;
        var signer = new WaiverSignerInput(new string('n', 151), new string('f', 21), new string('1', 60), new string('e', 200), today, 39m, 301m);
        var minors = Enumerable.Repeat(new WaiverMinorInput(new string('n', 151), today.AddDays(1), 251m, 4m), 101).ToList();

        var failures = await WorkshopTests.FailuresAsync(
            validator,
            Command("t") with { Signer = signer, Minors = minors, SignatureData = "data:text/plain;base64,AAA", AcceptedRules = false, Locale = "xx" });

        Assert.Contains("signer.full_name", failures);
        Assert.Contains("signer.fiscal_code", failures);
        Assert.Contains("signer.phone", failures);
        Assert.Contains("signer.email", failures);
        Assert.Contains("signer.birth_date", failures);
        Assert.Contains("signer.height_cm", failures);
        Assert.Contains("signer.weight_kg", failures);
        Assert.Contains("minors", failures);
        Assert.Contains("minors.100.birth_date", failures);
        Assert.Contains("signature_data", failures);
        Assert.Contains("accepted_rules", failures);
        Assert.Contains("locale", failures);
    }

    [Theory]
    [InlineData("data:image/png;base64,")]
    [InlineData("data:image/png;base64,AB CD")]
    [InlineData("image/png;base64,AAAA")]
    [InlineData("data:image/gif;base64,AAAA")]
    public async Task SignValidator_RejectsABadSignatureFormat(string data)
    {
        var validator = new SignWaiverCommandValidator(new AdventureParksHarness().Clock.Object);

        Assert.Equal(["signature_data"], await WorkshopTests.FailuresAsync(validator, Command("t") with { SignatureData = data }));
    }

    [Fact]
    public async Task SignValidator_RejectsAnOversizedSignatureAndAMalformedEmail()
    {
        var validator = new SignWaiverCommandValidator(new AdventureParksHarness().Clock.Object);
        var huge = "data:image/png;base64," + new string('A', AdventureParksDefaults.SignatureMaxLength);
        var command = Command("t");

        Assert.Equal(["signature_data"], await WorkshopTests.FailuresAsync(validator, command with { SignatureData = huge }));
        Assert.Equal(["signer.email"], await WorkshopTests.FailuresAsync(validator, command with { Signer = command.Signer! with { Email = "not-an-email" } }));
    }

    private static GetWaiverPageQueryHandler Page(AdventureParksHarness harness) =>
        new(harness.Access, harness.Settings, harness.Templates, harness.Waivers);

    private static SignWaiverCommandHandler Signer(AdventureParksHarness harness) =>
        new(harness.Access, harness.Settings, harness.Lines, harness.Participants, harness.Waivers, harness.Reader, harness.Clock.Object, harness.UnitOfWork.Object);

    private static SignWaiverCommand Command(string token, int minors = 1) => new()
    {
        Token = token,
        Signer = new WaiverSignerInput("Mario Rossi", "RSSMRA80A01H501U", "+39 333 1234567", "mario@example.com", new DateOnly(1980, 1, 1), 178m, 75m),
        Minors = [.. Enumerable.Range(0, minors).Select(i => new WaiverMinorInput("Minor " + i.ToString(CultureInfo.InvariantCulture), new DateOnly(2015, 5, 5), 125m, 28m))],
        SignatureData = Signature,
        AcceptedRules = true,
    };

    private static (Ticket Ticket, Tenant Tenant) Open(AdventureParksHarness harness, int headcount, params (string Size, int Quantity)[] lines)
    {
        var slot = harness.AddSlot();
        var tenant = new Tenant("Park", "Park SA");
        var ticket = new Ticket(slot, AdventureParksHarness.Today, "PK-WAIVER01", Guid.NewGuid().ToString("N"), "Mario Rossi", headcount);
        ticket.AssignTenant(tenant.Id);
        harness.Tickets.Items.Add(ticket);
        harness.TenantRecords.Items.Add(tenant);
        foreach (var (size, quantity) in lines)
        {
            harness.Lines.Items.Add(new TicketLine(ticket.Id, size, quantity));
        }

        return (ticket, tenant);
    }
}
