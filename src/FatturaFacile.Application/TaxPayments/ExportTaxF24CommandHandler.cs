// <copyright file="ExportTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ExportTaxF24Command"/> (Laravel "F24ExportService::export").</summary>
/// <param name="store">The delegations.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="pdf">The PDF layout.</param>
/// <param name="files">The file store.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class ExportTaxF24CommandHandler(
    TaxF24Store store,
    TaxpayerProfiles profiles,
    TaxF24PdfComposer pdf,
    ITreasuryFileStore files,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<ExportTaxF24Command, TaxF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxF24Dto> Handle(ExportTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxF24Dto> HandleCoreAsync(ExportTaxF24Command request, CancellationToken cancellationToken)
    {
        var f24 = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(f24.Status, TaxF24Statuses.Draft, StringComparison.Ordinal))
        {
            throw TaxPaymentErrors.F24NotValidated();
        }

        if (string.Equals(f24.Status, TaxF24Statuses.PaidReconciled, StringComparison.Ordinal))
        {
            throw TaxPaymentErrors.F24AlreadyReconciled();
        }

        var rows = await store.LinesOfAsync(f24.Id, cancellationToken).ConfigureAwait(false);
        var issues = await store.CheckAsync(f24, rows, cancellationToken).ConfigureAwait(false);
        if (issues.Count > 0)
        {
            throw TaxPaymentErrors.F24ValidationFailed(issues.Count);
        }

        var now = time.GetUtcNow().UtcDateTime;
        var entratel = string.Equals(f24.TransmissionChannel, TaxTransmissionChannels.AdeF24Entratel, StringComparison.Ordinal);
        var content = entratel
            ? TaxF24FlowBuilder.Entratel(f24, rows, now, (await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false)).FiscalCode ?? f24.TaxpayerFiscalCode)
            : TaxF24FlowBuilder.Cbi(f24, rows, now);
        var path = $"tax-payments/{tenants.TenantId:N}/{f24.Id:N}.pdf";
        var document = await pdf.RenderAsync(f24, rows, cancellationToken).ConfigureAwait(false);
        await files.SaveAsync(path, document, cancellationToken).ConfigureAwait(false);

        f24.PdfPath = path;
        f24.TelematicFileName = entratel ? f24.Reference + "_ENTRATEL.F24" : f24.Reference + "_CBI.CBI";
        f24.TelematicFileContent = content;
        f24.TelematicFileHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        f24.Status = TaxF24Statuses.Exported;
        f24.ExportedAt = now;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(f24, rows);
    }
}
