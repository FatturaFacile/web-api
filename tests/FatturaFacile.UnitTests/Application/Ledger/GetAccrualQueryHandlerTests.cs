// <copyright file="GetAccrualQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccrualQueryHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheAccrualWithTheStatusOfItsEntry()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft(), CancellationToken.None);

        var dto = await Handler().Handle(new GetAccrualQuery(created.Accrual.Id), CancellationToken.None);

        Assert.Equal((created.Accrual.Id, created.Entry.Id, JournalStatuses.Posted), (dto.Id, dto.JournalEntryId, dto.JournalStatus));
    }

    [Fact]
    public async Task Handle_AnAccrualWithoutAnEntryHasNoStatus()
    {
        var draft = _harness.Draft();
        var accrual = new Accrual(draft.AccrualType, draft.Description, 10m, draft.CoverageStart, draft.CoverageEnd, draft.CutoffDate, 120, 59, 5m, draft.IncomeStatementAccountId, draft.BalanceSheetAccountId, draft.CutoffDate.AddDays(1));
        _harness.Journals.Accruals.Items.Add(accrual);

        var dto = await Handler().Handle(new GetAccrualQuery(accrual.Id), CancellationToken.None);

        Assert.Null(dto.JournalStatus);
    }

    [Fact]
    public async Task Handle_AnUnknownAccrualIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetAccrualQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(AccrualErrors.AccrualNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetAccrualQueryHandler Handler() => new(_harness.Journals.Accruals, _harness.Journals.Entries);
}
