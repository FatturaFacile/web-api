// <copyright file="SaveTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Handles <see cref="SaveTaxF24Command"/>: totals, subtotals, net balance and channel are recomputed from the lines, the offset credits
/// are reserved, and a changed delegation goes back to draft.
/// </summary>
/// <param name="store">The delegations.</param>
/// <param name="writer">The delegation writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTaxF24CommandHandler(TaxF24Store store, TaxF24Writer writer, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTaxF24Command, TaxF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxF24Dto> Handle(SaveTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyHeader(TaxF24Delegation delegation, SaveTaxF24Command request)
    {
        delegation.ModelType = request.ModelType ?? delegation.ModelType;
        delegation.PaymentDueDate = request.PaymentDueDate ?? delegation.PaymentDueDate;
        delegation.TaxpayerFiscalCode = request.TaxpayerFiscalCode?.ToUpperInvariant() ?? delegation.TaxpayerFiscalCode;
        delegation.VatNumber = request.VatNumber ?? delegation.VatNumber;
        delegation.TaxpayerName = request.TaxpayerName ?? delegation.TaxpayerName;
        delegation.BankAccountId = request.BankAccountId ?? delegation.BankAccountId;
        delegation.Status = TaxF24Statuses.Draft;
    }

    private async Task<TaxF24Dto> HandleCoreAsync(SaveTaxF24Command request, CancellationToken cancellationToken)
    {
        var delegation = request.Id is { } id
            ? await store.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false)
            : await writer.CreateAsync(request.TaxpayerFiscalCode, request.PaymentDueDate!.Value, cancellationToken).ConfigureAwait(false);
        ApplyHeader(delegation, request);

        var rows = request.Id is null
            ? []
            : await store.LinesOfAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        if (request.Lines is { HasValue: true, Value: { } inputs })
        {
            rows = await writer.ReplaceAsync(delegation.Id, rows, inputs, cancellationToken).ConfigureAwait(false);
        }

        TaxF24Writer.Total(delegation, rows, request.TransmissionChannel);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
