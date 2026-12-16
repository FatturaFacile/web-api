// <copyright file="CreateFinancialSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Handles <see cref="CreateFinancialSnapshotCommand"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="computer">The balances of a date.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateFinancialSnapshotCommandHandler(IRepository<FinancialSnapshot> snapshots, SnapshotComputer computer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateFinancialSnapshotCommand, FinancialSnapshotDto>
{
    /// <inheritdoc/>
    public Task<FinancialSnapshotDto> Handle(CreateFinancialSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SnapshotValues Manual(CreateFinancialSnapshotCommand request) => new()
    {
        AccountsReceivableBalance = Rounded(request.AccountsReceivableBalance.Value),
        OverdueReceivablesBalance = Rounded(request.OverdueReceivablesBalance.Value),
        AccountsPayableBalance = Rounded(request.AccountsPayableBalance.Value),
        InventoryValuationBalance = Rounded(request.InventoryValuationBalance.Value),
        CashAndBankBalance = Rounded(request.CashAndBankBalance.Value),
        CreditSalesPeriod = Rounded(request.CreditSalesPeriod.Value),
        CreditPurchasesPeriod = Rounded(request.CreditPurchasesPeriod.Value),
        CogsPeriod = Rounded(request.CogsPeriod.Value),
    };

    private static decimal? Rounded(decimal? value) => value is { } number ? ControllingMath.Amount(number) : null;

    private static void Apply(FinancialSnapshot snapshot, SnapshotValues values)
    {
        snapshot.AccountsReceivableBalance = values.AccountsReceivableBalance ?? snapshot.AccountsReceivableBalance;
        snapshot.OverdueReceivablesBalance = values.OverdueReceivablesBalance ?? snapshot.OverdueReceivablesBalance;
        snapshot.AccountsPayableBalance = values.AccountsPayableBalance ?? snapshot.AccountsPayableBalance;
        snapshot.InventoryValuationBalance = values.InventoryValuationBalance ?? snapshot.InventoryValuationBalance;
        snapshot.CashAndBankBalance = values.CashAndBankBalance ?? snapshot.CashAndBankBalance;
        snapshot.CreditSalesPeriod = values.CreditSalesPeriod ?? snapshot.CreditSalesPeriod;
        snapshot.CreditPurchasesPeriod = values.CreditPurchasesPeriod ?? snapshot.CreditPurchasesPeriod;
        snapshot.CogsPeriod = values.CogsPeriod ?? snapshot.CogsPeriod;
        snapshot.NetWorkingCapital = ControllingMath.Amount(
            (values.InventoryValuationBalance ?? 0m) + (values.AccountsReceivableBalance ?? 0m) - (values.AccountsPayableBalance ?? 0m));
    }

    private async Task<FinancialSnapshotDto> HandleCoreAsync(CreateFinancialSnapshotCommand request, CancellationToken cancellationToken)
    {
        var date = request.SnapshotDate.Value!.Value;
        var values = string.Equals(request.Mode.Value, "manual", StringComparison.Ordinal)
            ? Manual(request)
            : await computer.ComputeAsync(date, cancellationToken).ConfigureAwait(false);
        var existing = (await snapshots.ListAsync(s => s.SnapshotDate == date, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var snapshot = existing ?? new FinancialSnapshot { SnapshotDate = date, FiscalYear = date.Year, FiscalMonth = date.Month };
        Apply(snapshot, values);
        if (existing is null)
        {
            await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            snapshots.Update(snapshot);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<FinancialSnapshotDto>(snapshot);
    }
}
