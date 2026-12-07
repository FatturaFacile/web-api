// <copyright file="PayWithholdingSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="PayWithholdingSettlementCommand"/>: needs accounting access (Laravel policy "calculate").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="lines">The settlement line repository.</param>
/// <param name="payment">The payment service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayWithholdingSettlementCommandHandler(
    LedgerAccountingAccess access,
    IRepository<WithholdingSettlement> settlements,
    IRepository<WithholdingSettlementLine> lines,
    WithholdingSettlementPaymentService payment,
    IUnitOfWork unitOfWork) : IRequestHandler<PayWithholdingSettlementCommand, WithholdingSettlementDto>
{
    /// <inheritdoc/>
    public Task<WithholdingSettlementDto> Handle(PayWithholdingSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingSettlementDto> HandleCoreAsync(PayWithholdingSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WithholdingSettlementErrors.Missing();
        await payment.PayAsync(settlement, request.PaymentDate.GetValueOrDefault(), request.BankAccountId, cancellationToken).ConfigureAwait(false);
        settlements.Update(settlement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.WithholdingSettlementId == settlement.Id, cancellationToken).ConfigureAwait(false);
        return WithholdingSettlementDto.From(settlement, [.. rows.OrderBy(l => l.PaidAt).ThenBy(l => l.Id)]);
    }
}
