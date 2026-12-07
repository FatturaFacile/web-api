// <copyright file="PayTaxSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="PayTaxSettlementCommand"/>: needs accounting access (Laravel policy "pay").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="posting">The settlement posting service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayTaxSettlementCommandHandler(
    LedgerAccountingAccess access,
    IRepository<VatSettlement> settlements,
    VatSettlementPostingService posting,
    IUnitOfWork unitOfWork) : IRequestHandler<PayTaxSettlementCommand, VatSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatSettlementDto> Handle(PayTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatSettlementDto> HandleCoreAsync(PayTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        await posting.PayAsync(settlement, request.PaymentDate.GetValueOrDefault(), request.BankAccountId, cancellationToken).ConfigureAwait(false);
        settlements.Update(settlement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VatSettlementDto.From(settlement);
    }
}
