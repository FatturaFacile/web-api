// <copyright file="ExportSiiQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Handles <see cref="ExportSiiQuery"/>: the VAT register of the book (sales for the issued invoices, purchases for the received
/// ones) written as the SII document of the company. The holder is the tenant; its NIF is the VAT number without the "ES" prefix, or
/// the fiscal code.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="book">The VAT register book.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ExportSiiQueryHandler(LedgerAccountingAccess access, VatRegisterBook book, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
    : IRequestHandler<ExportSiiQuery, LedgerExportFile>
{
    private const string SpanishPrefix = "ES";

    /// <summary>
    /// Finds the NIF of a company: the VAT number without the "ES" prefix, else the fiscal code.
    /// </summary>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <returns>The NIF, or an empty text when the company has neither.</returns>
    public static string TaxId(string? vatNumber, string? fiscalCode)
    {
        var vat = vatNumber?.Trim() ?? string.Empty;
        var stripped = vat.StartsWith(SpanishPrefix, StringComparison.OrdinalIgnoreCase) ? vat[SpanishPrefix.Length..] : vat;
        return stripped.Length > 0 ? stripped : fiscalCode?.Trim() ?? string.Empty;
    }

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportSiiQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportSiiQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!SiiTypes.All.Contains(request.Type, StringComparer.Ordinal))
        {
            throw CountryReturnErrors.UnknownSiiType(request.Type);
        }

        var first = request.From.GetValueOrDefault();
        var last = request.To.GetValueOrDefault();
        var register = await book.BuildAsync(SiiTypes.RegisterOf(request.Type), first, last, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        return SiiXmlWriter.Write(request.Type, register, tenant?.LegalName ?? string.Empty, TaxId(tenant?.VatNumber, tenant?.FiscalCode), first, last);
    }
}
