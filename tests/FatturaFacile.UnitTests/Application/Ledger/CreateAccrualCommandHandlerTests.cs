// <copyright file="CreateAccrualCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateAccrualCommandHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_PostsTheAccrualAndReturnsItsDto()
    {
        var draft = _harness.Draft();
        var costCenter = Guid.NewGuid();

        var dto = await new CreateAccrualCommandHandler(_harness.Service).Handle(Command(draft, costCenter), CancellationToken.None);

        Assert.Equal((AccrualTypes.PrepaidExpense, "590.0000", "610.0000", JournalStatuses.Posted), (dto.AccrualType, dto.Amount, dto.RecognizedAmount, dto.JournalStatus));
        Assert.Equal((costCenter, "2026-12-31", "2027-01-01"), (dto.CostCenterId, dto.CutoffDate, dto.ReversalDate));
        Assert.NotNull(dto.JournalEntryId);
        Assert.Single(_harness.Journals.Accruals.Added);
    }

    [Fact]
    public async Task Handle_AnAccountOfTheWrongTypeIsRefused()
    {
        var draft = _harness.Draft() with { BalanceSheetAccountId = _harness.Deferred.Id };

        await Assert.ThrowsAsync<RequestValidationException>(() => new CreateAccrualCommandHandler(_harness.Service).Handle(Command(draft, costCenterId: null), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateAccrualCommandHandler(_harness.Service).Handle(null!, CancellationToken.None));

    private static CreateAccrualCommand Command(AccrualDraft draft, Guid? costCenterId) => new()
    {
        AccrualType = draft.AccrualType,
        Description = draft.Description,
        TotalAmount = draft.TotalAmount,
        CoverageStart = draft.CoverageStart,
        CoverageEnd = draft.CoverageEnd,
        CutoffDate = draft.CutoffDate,
        IncomeStatementAccountId = draft.IncomeStatementAccountId,
        BalanceSheetAccountId = draft.BalanceSheetAccountId,
        CostCenterId = costCenterId,
    };
}
