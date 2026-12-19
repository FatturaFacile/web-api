// <copyright file="CreateJournalCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateJournalCommandValidatorTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly StubProjectLookup _projects = new();
    private readonly CreateJournalCommandValidator _validator;

    public CreateJournalCommandValidatorTests()
    {
        _validator = new CreateJournalCommandValidator(_harness.Ledger.FiscalPeriods, _harness.Ledger.Accounts, _harness.Ledger.CostCenters, _harness.Ledger.ProfitCenters, _projects);
    }

    [Fact]
    public async Task Validate_AcceptsABalancedJournal() =>
        Assert.True((await _validator.ValidateAsync(Valid())).IsValid);

    [Fact]
    public async Task Validate_RequiresTheDateTheDescriptionAndTheLines()
    {
        var result = await _validator.ValidateAsync(new CreateJournalCommand());

        Assert.Equal(["description", "lines", "posting_date"], Fields(result));
    }

    [Fact]
    public async Task Validate_ChecksThePeriodTheChoicesAndTheReversalDate()
    {
        var command = Valid() with
        {
            FiscalPeriodId = Guid.NewGuid(),
            AutoReverseOn = March,
            LedgerType = "other",
            JournalType = JournalTypes.Closing,
            Status = JournalStatuses.Rejected,
            PostToLedgers = ["tax", "nope"],
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["auto_reverse_on", "fiscal_period_id", "journal_type", "ledger_type", "post_to_ledgers.1", "status"], Fields(result));
    }

    [Fact]
    public async Task Validate_RefusesTooManyBooksALongDescriptionAndASystemSource()
    {
        var command = Valid() with
        {
            Description = new string('d', JournalTypes.DescriptionMaxLength + 1),
            SourceDocumentType = JournalTypes.SystemSources[0],
            PostToLedgers = ["tax", "ifrs", "01", "02"],
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["description", "post_to_ledgers", "source_document_type"], Fields(result));
    }

    [Fact]
    public async Task Validate_ChecksTheProjectOfEveryLine()
    {
        var known = _projects.Add("P-1");
        _projects.AcceptAll = false;
        var lines = Valid().Lines!;
        var command = Valid() with { Lines = [lines[0] with { ProjectId = known }, lines[1] with { ProjectId = Guid.NewGuid() }] };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["lines.1.project_id"], Fields(result));
        Assert.True((await _validator.ValidateAsync(Valid() with { Lines = [lines[0] with { ProjectId = known }, lines[1]] })).IsValid);
    }

    [Fact]
    public async Task Validate_RefusesALongSourceType()
    {
        var result = await _validator.ValidateAsync(Valid() with { SourceDocumentType = new string('s', JournalTypes.SourceTypeMaxLength + 1) });

        Assert.Equal(["source_document_type"], Fields(result));
    }

    [Fact]
    public async Task Validate_ChecksEveryLineUnderItsIndex()
    {
        var command = Valid() with
        {
            Lines =
            [
                new JournalLineRequest(null, null, null, null, null, null, null, null, null, null, null),
                new JournalLineRequest(Guid.NewGuid(), -1m, null, null, Guid.NewGuid(), Guid.NewGuid(), "other", null, null, March, null),
            ],
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(
            ["lines.0.account_id", "lines.0.credit_amount", "lines.0.debit_amount", "lines.1.account_id", "lines.1.competence_end_date", "lines.1.cost_center_id", "lines.1.debit_amount", "lines.1.partner_type", "lines.1.profit_center_id"],
            Fields(result));
    }

    [Fact]
    public async Task Validate_ChecksTheCompetenceDates()
    {
        var accountId = _harness.Debit.Id;
        JournalLineRequest[] lines =
        [
            new(accountId, 1m, null, null, null, null, null, null, null, null, March),
            new(accountId, 1m, null, null, null, null, null, null, null, March, March.AddDays(-1)),
            new(accountId, 1m, null, null, null, null, "customer", Guid.NewGuid(), null, March, March),
        ];

        var result = await _validator.ValidateAsync(Valid() with { Lines = [.. lines, new JournalLineRequest(_harness.Credit.Id, null, 3m, null, null, null, null, null, null, null, null)] });

        Assert.Equal(["lines.0.competence_start_date", "lines.1.competence_end_date"], Fields(result));
    }

    [Fact]
    public async Task Validate_RequiresAtLeastTheMinimumOfLines()
    {
        var result = await _validator.ValidateAsync(Valid() with { Lines = [new JournalLineRequest(_harness.Debit.Id, 1m, null, null, null, null, null, null, null, null, null)] });

        Assert.Equal(["lines"], Fields(result));
    }

    [Fact]
    public void WriteStatuses_AreDraftAndPosted() =>
        Assert.Equal([JournalStatuses.Draft, JournalStatuses.Posted], CreateJournalCommandValidator.WriteStatuses);

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateJournalCommand Valid() =>
        new()
        {
            PostingDate = March,
            Description = "Sale",
            Status = JournalStatuses.Posted,
            Lines =
            [
                new JournalLineRequest(_harness.Debit.Id, 100m, null, null, null, null, null, null, null, null, null),
                new JournalLineRequest(_harness.Credit.Id, null, 100m, null, null, null, null, null, null, null, null),
            ],
        };
}
