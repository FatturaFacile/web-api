// <copyright file="StatementRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class StatementRequestTests
{
    [Fact]
    public void ThePeriodOfAStatement_NeedsAnAgentAndTwoDaysInOrder()
    {
        var validator = new GenerateStatementCommandValidator();
        var agent = new Optional<Guid?>(Guid.CreateVersion7());
        var first = new Optional<DateOnly?>(new DateOnly(2026, 1, 1));
        var last = new Optional<DateOnly?>(new DateOnly(2026, 3, 31));

        Assert.True(validator.Validate(new GenerateStatementCommand { AgentProfileId = agent, PeriodStart = first, PeriodEnd = last }).IsValid);
        Assert.True(validator.Validate(new GenerateStatementCommand { AgentProfileId = agent, PeriodStart = first, PeriodEnd = first, PeriodType = new(PeriodTypes.Monthly) }).IsValid);
        Assert.Equal(["agent_profile_id", "period_end", "period_start"], Fields(validator.Validate(new GenerateStatementCommand())));
        Assert.Equal(["period_end"], Fields(validator.Validate(new GenerateStatementCommand { AgentProfileId = agent, PeriodStart = last, PeriodEnd = first })));
        Assert.Equal(["period_type"], Fields(validator.Validate(new GenerateStatementCommand { AgentProfileId = agent, PeriodStart = first, PeriodEnd = last, PeriodType = new("yearly") })));
    }

    [Fact]
    public void ThePreviewOfAStatement_FollowsTheSameRules()
    {
        var validator = new PreviewStatementQueryValidator();

        Assert.Equal(["agent_profile_id", "period_end", "period_start"], Fields(validator.Validate(new PreviewStatementQuery())));
        Assert.True(validator.Validate(new PreviewStatementQuery { AgentProfileId = new(Guid.CreateVersion7()), PeriodStart = new(new DateOnly(2026, 1, 1)), PeriodEnd = new(new DateOnly(2026, 1, 2)) }).IsValid);
    }

    [Fact]
    public void TheListOfTheStatements_IsValidated()
    {
        var validator = new ListStatementsQueryValidator();

        Assert.True(validator.Validate(new ListStatementsQuery(null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListStatementsQuery(Guid.CreateVersion7().ToString(), "draft", "2026", "200", "2")).IsValid);
        Assert.True(validator.Validate(new ListStatementsQuery(" ", " ", " ", " ", " ")).IsValid);
        Assert.Equal(["agent_profile_id", "per_page", "status", "year"], Fields(validator.Validate(new ListStatementsQuery("x", new string('s', 21), "1999", "500", null))));
        Assert.Equal(["year"], Fields(validator.Validate(new ListStatementsQuery(null, null, "abc", null, null))));
        Assert.Contains(validator.Validate(new ListStatementsQuery(null, null, null, "abc", null)).Errors, e => e.ErrorMessage.Contains("integer", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ListStatementsQuery(null, null, null, "0", null)).Errors, e => e.ErrorMessage.Contains("at least 1", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ListStatementsQuery(null, null, null, "201", null)).Errors, e => e.ErrorMessage.Contains("greater than 200", StringComparison.Ordinal));
    }

    [Fact]
    public void ThePaymentAndTheDispatch_AreValidated()
    {
        var pay = new PayStatementCommandValidator();
        var send = new SendStatementCommandValidator();

        Assert.True(pay.Validate(new PayStatementCommand()).IsValid);
        Assert.True(pay.Validate(new PayStatementCommand { Reference = new(new string('r', 120)) }).IsValid);
        Assert.Equal(["reference"], Fields(pay.Validate(new PayStatementCommand { Reference = new(new string('r', 121)) })));
        Assert.True(send.Validate(new SendStatementCommand()).IsValid);
        Assert.True(send.Validate(new SendStatementCommand { Recipient = new("anna@agents.test"), Locale = new("fr") }).IsValid);
        Assert.Equal(["locale", "recipient"], Fields(send.Validate(new SendStatementCommand { Recipient = new("not-an-address"), Locale = new("es") })));
        Assert.True(new PrepareSelfBillingCommandValidator().Validate(new PrepareSelfBillingCommand()).IsValid);
    }

    [Fact]
    public void TheJsonOfAStatement_IsReadAsTextOrNumbers()
    {
        var root = JsonElement.Parse("""{"a":"1.50","b":2,"c":"x","d":null,"e":true,"f":{"g":"3"}}""");

        Assert.Equal(1.5m, StatementJson.Property(root, "a"));
        Assert.Equal(2m, StatementJson.Property(root, "b"));
        Assert.Null(StatementJson.Property(root, "c"));
        Assert.Null(StatementJson.Property(root, "d"));
        Assert.Null(StatementJson.Property(root, "e"));
        Assert.Null(StatementJson.Property(root, "missing"));
        Assert.Null(StatementJson.Property(root.GetProperty("a"), "a"));
        Assert.Equal(3m, StatementJson.Property(root.GetProperty("f"), "g"));
        Assert.Equal(7m, StatementJson.Number(JsonElement.Parse("7")));
    }

    [Fact]
    public void TheSnapshotOfTheBalance_IsStoredAndRestored()
    {
        var balance = new AgentYearBalance(Guid.CreateVersion7(), 2026)
        {
            CommissionYtd = 100m,
            EnasarcoBaseYtd = 90m,
            EnasarcoAgentYtd = 8m,
            EnasarcoCompanyYtd = 7m,
            FirrYtd = 4m,
            Massimale = 40000m,
        };
        var snapshot = new StatementSnapshot
        {
            Fiscal = FiscalFiguresDto.From(new FiscalFigures { Mandate = "multi", AppliesEnasarco = true, VatRate = 22m, WithholdingRate = 23m }),
            BalanceBefore = YearBalanceSnapshot.From(balance),
            Actor = null,
        }.ToJson();
        var restored = new AgentYearBalance(balance.AgentProfileId, 2026) { CommissionYtd = 1m, Minimale = 5m };

        Assert.True(YearBalanceSnapshot.TryRestore(snapshot, restored));

        Assert.Equal(100m, restored.CommissionYtd);
        Assert.Equal(90m, restored.EnasarcoBaseYtd);
        Assert.Equal(8m, restored.EnasarcoAgentYtd);
        Assert.Equal(7m, restored.EnasarcoCompanyYtd);
        Assert.Equal(4m, restored.FirrYtd);
        Assert.Equal(40000m, restored.Massimale);
        Assert.Null(restored.Minimale);
        Assert.Equal("22.0000", StatementSnapshot.FiscalRate(snapshot, "vat_rate"));
        Assert.Equal("23.0000", StatementSnapshot.FiscalRate(snapshot, "withholding_rate"));
        Assert.Null(StatementSnapshot.FiscalRate(snapshot, "unknown"));
        Assert.Throws<ArgumentNullException>(() => YearBalanceSnapshot.From(null!));
        Assert.Throws<ArgumentNullException>(() => YearBalanceSnapshot.TryRestore(snapshot, null!));
    }

    [Fact]
    public void ASnapshotThatIsMissingOrMalformed_RestoresNothingAndHoldsNoRate()
    {
        var balance = new AgentYearBalance(Guid.CreateVersion7(), 2026) { CommissionYtd = 5m };

        Assert.False(YearBalanceSnapshot.TryRestore(null, balance));
        Assert.False(YearBalanceSnapshot.TryRestore(JsonElement.Parse("[]"), balance));
        Assert.False(YearBalanceSnapshot.TryRestore(JsonElement.Parse("""{"balance_before":3}"""), balance));
        Assert.False(YearBalanceSnapshot.TryRestore(JsonElement.Parse("{}"), balance));
        Assert.True(YearBalanceSnapshot.TryRestore(JsonElement.Parse("""{"balance_before":{}}"""), balance));
        Assert.Equal(0m, balance.CommissionYtd);
        Assert.Null(StatementSnapshot.FiscalRate(null, "vat_rate"));
        Assert.Null(StatementSnapshot.FiscalRate(JsonElement.Parse("[]"), "vat_rate"));
        Assert.Null(StatementSnapshot.FiscalRate(JsonElement.Parse("{}"), "vat_rate"));
    }

    [Fact]
    public async Task TheNumbers_FollowTheHighestOneOfTheYear()
    {
        var world = new StatementsHarness();
        var agent = Guid.CreateVersion7();
        world.Statements.Items.Add(new Statement(agent, "EC-2026-00009", PeriodTypes.Custom, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "CHF") { SelfBillingNumber = "AF-2026-00004" });
        world.Statements.Items.Add(new Statement(agent, "EC-2026-00010", PeriodTypes.Custom, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), "CHF"));
        world.Statements.Items.Add(new Statement(agent, "EC-2025-00077", PeriodTypes.Custom, new DateOnly(2025, 2, 1), new DateOnly(2025, 2, 28), "CHF"));
        world.Statements.Items.Add(new Statement(agent, "EC-2027-xyz", PeriodTypes.Custom, new DateOnly(2027, 2, 1), new DateOnly(2027, 2, 28), "CHF"));

        Assert.Equal("EC-2026-00011", await world.Numbering.NextStatementAsync(2026, CancellationToken.None));
        Assert.Equal("EC-2025-00078", await world.Numbering.NextStatementAsync(2025, CancellationToken.None));
        Assert.Equal("EC-2024-00001", await world.Numbering.NextStatementAsync(2024, CancellationToken.None));
        Assert.Equal("EC-2027-00001", await world.Numbering.NextStatementAsync(2027, CancellationToken.None));
        Assert.Equal("AF-2026-00005", await world.Numbering.NextInvoiceAsync(2026, CancellationToken.None));
        Assert.Equal("AF-2025-00001", await world.Numbering.NextInvoiceAsync(2025, CancellationToken.None));
        Assert.Equal("2026", StatementErrors.YearText(2026));
    }

    [Fact]
    public void TheAmountsOfAPdf_AreGroupedByThousandsWithAnApostrophe()
    {
        Assert.Equal("1'234'567.50", StatementPdfRenderer.Money("1234567.5"));
        Assert.Equal("0.00", StatementPdfRenderer.Money("0"));
        Assert.Equal("-1'000.00", StatementPdfRenderer.Money("-1000.00"));
        Assert.Equal("n/a", StatementPdfRenderer.Money("n/a"));
        Assert.Equal("statement-EC-1.pdf", StatementPdfRenderer.FileNameOf("EC-1"));
        Assert.Throws<ArgumentNullException>(() => StatementPdfRenderer.Money(null!));
    }

    [Fact]
    public async Task ALabel_IsTranslatedWithItsPlaceholdersOrFallsBackToEnglish()
    {
        var world = new StatementsHarness();
        world.Translator
            .Setup(t => t.TranslateAsync("agent_commissions.statement.title", LocaleCode.GermanSwitzerland, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Provisionsabrechnung");

        var german = await world.Renderer.LabelAsync("title", LocaleCode.GermanSwitzerland, parameters: null, CancellationToken.None);
        var english = await world.Renderer.LabelAsync("title", locale: null, parameters: null, CancellationToken.None);
        var filled = await world.Renderer.LabelAsync("mail_subject", locale: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = "EC-1", ["unused"] = null }, CancellationToken.None);
        var unknown = await world.Renderer.LabelAsync("something_new", locale: null, parameters: null, CancellationToken.None);

        Assert.Equal("Provisionsabrechnung", german);
        Assert.Equal("Commission statement", english);
        Assert.Equal("Commission statement EC-1", filled);
        Assert.Equal("something_new", unknown);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Renderer.LabelAsync(null!, locale: null, parameters: null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Renderer.RenderAsync(null!, locale: null, CancellationToken.None));
    }

    [Fact]
    public async Task APdfOfAStatementWithoutLines_ShowsTheCeilingNoteAndClipsLongNames()
    {
        var world = new StatementsHarness();
        var statement = new Statement(Guid.CreateVersion7(), "EC-2026-00001", PeriodTypes.Custom, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), "EUR") { MassimaleReached = true };
        var dto = StatementDto.From(statement, profile: null, representative: null, lines: null);
        var line = new StatementLineDto(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), null, null, new string('N', 40), "primary", "collected", "10.00", null, "1.00");

        var empty = Encoding.Latin1.GetString(await world.Renderer.RenderAsync(dto, locale: null, CancellationToken.None));
        var withLine = Encoding.Latin1.GetString(await world.Renderer.RenderAsync(dto with { Lines = [line] }, locale: null, CancellationToken.None));

        Assert.Contains("Yearly Enasarco ceiling reached", empty, StringComparison.Ordinal);
        Assert.Contains(" |  | " + new string('N', 24) + " | Collected | 10.00 |  | 1.00", withLine, StringComparison.Ordinal);
        Assert.DoesNotContain(new string('N', 25), withLine, StringComparison.Ordinal);
    }

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
