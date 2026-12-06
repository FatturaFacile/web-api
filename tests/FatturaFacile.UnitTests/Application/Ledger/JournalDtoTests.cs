// <copyright file="JournalDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalDtoTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task From_MapsTheJournalAndOrdersItsLines()
    {
        var posted = await _harness.PostAsync(March, 40m);

        var dto = JournalDto.From(new PostedJournal(posted.Entry, [posted.Lines[1], posted.Lines[0]]));

        Assert.Equal(("2026-03-31", "40.0000", JournalStatuses.Posted, 1), (dto.PostingDate, dto.TotalAmount, dto.Status, dto.JournalNumber));
        Assert.Equal(new[] { 1, 2 }, dto.Lines.Select(l => l.LineNumber));
        Assert.NotNull(dto.PostedAt);
        Assert.Null(dto.ReversedAt);
        Assert.Null(dto.OpenNotesCount);
    }

    [Fact]
    public async Task From_LeavesTheOpenNotesOutWhenNullAndKeepsThemWhenGiven()
    {
        var posted = await _harness.PostAsync(March);

        var without = JsonSerializer.SerializeToElement(JournalDto.From(posted.Entry, posted.Lines));
        var with = JsonSerializer.SerializeToElement(JournalDto.From(posted.Entry, posted.Lines, openNotesCount: 3));

        Assert.False(without.TryGetProperty("OpenNotesCount", out _));
        Assert.Equal(3, with.GetProperty("OpenNotesCount").GetInt32());
    }

    [Fact]
    public void From_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => JournalDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => JournalDto.From(null!, []));
        Assert.Throws<ArgumentNullException>(() => JournalLineDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => RecurringJournalDto.From(null!));
    }

    [Fact]
    public async Task LineFrom_KeepsTheFunctionalAmountsAndTheCompetenceDates()
    {
        var posted = await _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with
            {
                Lines =
                [
                    new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 10m, CompetenceStartDate = March, CompetenceEndDate = March.AddDays(5) },
                    new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 10m },
                ],
            },
            actor: null,
            CancellationToken.None);

        var line = JournalLineDto.From(posted.Lines[0]);

        Assert.Equal((10d, 10d, 10d, "2026-03-31", "2026-04-05"), (line.DebitAmount, line.AmountInFunctionalCurrency, line.FunctionalDebit, line.CompetenceStartDate, line.CompetenceEndDate));
    }

    [Fact]
    public void RecurringFrom_MapsTheTemplateAndItsRuns()
    {
        var template = new RecurringJournal("Rent", "Monthly rent", "monthly", March, endDate: null, reverseNextDay: true, "[]");
        var run = new RecurringJournalRun(template.Id, March, Guid.NewGuid());

        var plain = RecurringJournalDto.From(template);
        var detailed = RecurringJournalDto.From(template, [run]);

        Assert.Equal(("Rent", "monthly", "2026-03-31", true, "active"), (plain.Name, plain.Frequency, plain.NextRunDate, plain.ReverseNextDay, plain.Status));
        Assert.Null(plain.Runs);
        Assert.Null(plain.EndDate);
        Assert.Equal(new RecurringRunDto("2026-03-31", run.JournalEntryId), Assert.Single(detailed.Runs!));
        Assert.False(JsonSerializer.SerializeToElement(plain).TryGetProperty("Runs", out _));
    }
}
