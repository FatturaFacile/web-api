// <copyright file="ReceiptPdfDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>Prints a fee receipt, in the simple or in the full form, for the staff and for the member area.</summary>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The active company.</param>
/// <param name="protector">The field protection.</param>
/// <param name="translator">The translator.</param>
public sealed class ReceiptPdfDocument(
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    ISecretProtector protector,
    ITranslator translator)
{
    private const string Group = "associations.pdf.";

    /// <summary>Renders a receipt with the holder data frozen at issue.</summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<AssociationFileDto> RenderAsync(AssociationReceipt receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return RenderCoreAsync(receipt, cancellationToken);
    }

    private async Task<AssociationFileDto> RenderCoreAsync(AssociationReceipt receipt, CancellationToken cancellationToken)
    {
        var holder = JsonSerializer.Deserialize<ReceiptHolder>(protector.Unprotect(receipt.HolderProtected))!;
        var company = tenants.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var amount = string.Create(CultureInfo.InvariantCulture, $"{receipt.Amount:0.00} {company?.DefaultCurrency ?? "EUR"}");
        List<(string Key, string Fallback, string? Value)> rows =
        [
            ("date", "Date", receipt.IssuedOn.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
            ("received_from", "Received from", holder.Payer ?? holder.Name),
            ("on_behalf_of", "On behalf of", holder.Payer is null ? null : holder.Name),
            ("for", "For", receipt.Description),
            ("amount", "Amount", amount),
            ("tax_code", "Tax code", holder.TaxCode),
            ("birth_date", "Date of birth", holder.BirthDate),
            ("address", "Address", holder.Address),
            ("email", "Email", holder.Email),
        ];

        List<string> lines = [string.IsNullOrWhiteSpace(company?.LegalName) ? company?.Name ?? string.Empty : company.LegalName];
        if (!string.IsNullOrWhiteSpace(company?.FiscalCode))
        {
            lines.Add(company.FiscalCode);
        }

        lines.Add(string.Empty);
        foreach (var (key, fallback, value) in rows.Where(r => !string.IsNullOrWhiteSpace(r.Value)))
        {
            lines.Add($"{await TextAsync(key, fallback, cancellationToken).ConfigureAwait(false)}: {value}");
        }

        if (receipt.CancelledAt is not null)
        {
            lines.Add(await TextAsync("cancelled", "CANCELLED", cancellationToken).ConfigureAwait(false));
        }

        var title = await TextAsync("receipt_title", "Receipt", cancellationToken).ConfigureAwait(false);
        var fileName = string.Concat(receipt.Number.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '_'));
        return new AssociationFileDto(SimplePdfWriter.Write($"{title} {receipt.Number}", lines), "application/pdf", $"receipt-{fileName}.pdf");
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(Group + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
}
