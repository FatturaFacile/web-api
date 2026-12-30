// <copyright file="GetDonationReceiptPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Handles <see cref="GetDonationReceiptPdfQuery"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The active company.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetDonationReceiptPdfQueryHandler(
    IRepository<AssociationDonationReceipt> receipts,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    ISecretProtector protector)
    : IRequestHandler<GetDonationReceiptPdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetDonationReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetDonationReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        var receipt = await receipts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Receipt not found.");
        var company = tenants.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var holder = DonationMapping.Holder(receipt, protector);
        List<string> lines =
        [
            company?.LegalName ?? string.Empty,
            string.Create(CultureInfo.InvariantCulture, $"Date: {receipt.IssuedOn:yyyy-MM-dd}"),
            $"Donor: {holder.Name}",
            $"Tax code: {holder.TaxCode}",
            $"Address: {holder.Address}",
            string.Create(CultureInfo.InvariantCulture, $"Received on: {holder.ReceivedOn:yyyy-MM-dd}"),
            string.Create(CultureInfo.InvariantCulture, $"Amount: {receipt.Amount:0.00}"),
            holder.InKindDescription is null ? $"Payment: {holder.PaymentMethod}" : $"In kind: {holder.InKindDescription}",
            $"Campaign: {holder.Campaign}",
        ];
        if (receipt.CancelledAt is not null)
        {
            lines.Add($"CANCELLED: {receipt.CancellationReason}");
        }

        return new AssociationFileDto(SimplePdfWriter.Write($"Donation receipt {receipt.Number}", lines), "application/pdf", $"donation-{receipt.Number}.pdf");
    }
}
