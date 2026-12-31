// <copyright file="GetAreaReceiptPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="GetAreaReceiptPdfQuery"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="protector">The secret protector.</param>
public sealed class GetAreaReceiptPdfQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationReceipt> receipts,
    ISecretProtector protector)
    : IRequestHandler<GetAreaReceiptPdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetAreaReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetAreaReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var receipt = await receipts.GetByIdAsync(request.ReceiptId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Receipt not found.");
        _ = access.Subject(receipt.MemberId);
        var holder = JsonSerializer.Deserialize<ReceiptHolder>(protector.Unprotect(receipt.HolderProtected))!;

        List<string> lines =
        [
            $"Number: {receipt.Number}",
            $"Date: {receipt.IssuedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}",
            $"Name: {holder.Name}",
        ];
        (string Label, string? Value)[] optional =
        [
            ("Paid by", holder.Payer),
            ("Tax code", holder.TaxCode),
            ("Birth date", holder.BirthDate),
            ("Email", holder.Email),
            ("Address", holder.Address),
        ];
        lines.AddRange(optional.Where(o => !string.IsNullOrWhiteSpace(o.Value)).Select(o => $"{o.Label}: {o.Value}"));
        lines.Add($"Description: {receipt.Description}");
        lines.Add($"Amount: {receipt.Amount.ToString("0.00", CultureInfo.InvariantCulture)}");
        if (receipt.CancelledAt is not null)
        {
            lines.Add("CANCELLED");
        }

        var fileName = string.Concat(receipt.Number.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '_'));
        return new AssociationFileDto(SimplePdfWriter.Write("Receipt", lines), "application/pdf", $"receipt-{fileName}.pdf");
    }
}
