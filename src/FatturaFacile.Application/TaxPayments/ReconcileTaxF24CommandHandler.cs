// <copyright file="ReconcileTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ReconcileTaxF24Command"/>: the delegation becomes paid and the bank settlement is posted.</summary>
/// <param name="store">The delegations.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="files">The file store.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReconcileTaxF24CommandHandler(
    TaxF24Store store,
    TaxF24LedgerPoster poster,
    ITreasuryFileStore files,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReconcileTaxF24Command, TaxF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxF24Dto> Handle(ReconcileTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxF24Dto> HandleCoreAsync(ReconcileTaxF24Command request, CancellationToken cancellationToken)
    {
        var f24 = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(f24.Status, TaxF24Statuses.PaidReconciled, StringComparison.Ordinal))
        {
            throw TaxPaymentErrors.F24AlreadyReconciled();
        }

        if (!string.Equals(f24.Status, TaxF24Statuses.Exported, StringComparison.Ordinal))
        {
            throw TaxPaymentErrors.F24NotExported();
        }

        var (parsedProtocol, parsedPaidOn) = request.Receipt is { } upload ? TaxQuietanzaReader.Read(upload.Content.Span) : default;
        var protocol = string.IsNullOrEmpty(request.ProtocolNumber) ? parsedProtocol : request.ProtocolNumber;
        if (string.IsNullOrEmpty(protocol) || (request.PaidOn ?? parsedPaidOn) is not { } paidOn)
        {
            throw TaxPaymentErrors.QuietanzaIncomplete();
        }

        if (request.Receipt is { } receipt)
        {
            var extension = Path.GetExtension(receipt.FileName).ToLowerInvariant();
            var path = $"tax-payments/{tenants.TenantId:N}/{f24.Id:N}-quietanza{extension}";
            await files.SaveAsync(path, receipt.Content, cancellationToken).ConfigureAwait(false);
            f24.QuietanzaPdfPath = path;
        }

        f24.PaymentJournalEntryId = await poster.PostPaymentAsync(f24, paidOn, cancellationToken).ConfigureAwait(false);
        f24.QuietanzaProtocolNumber = protocol;
        f24.QuietanzaPaidOn = paidOn;
        f24.Status = TaxF24Statuses.PaidReconciled;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesOfAsync(f24.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(f24, rows);
    }
}
