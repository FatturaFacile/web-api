// <copyright file="EbillPaymentSlipResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Chooses the account and reference of an invoice and reads the creditor address (Laravel "SwissQrBillService").
/// </summary>
public static class EbillPaymentSlipResolver
{
    private const int NameMaxLength = 70;
    private const int PostalCodeMaxLength = 16;
    private const int CityMaxLength = 35;

    /// <summary>
    /// Resolves the payment data.
    /// </summary>
    /// <param name="tenant">The biller.</param>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The data, or <see langword="null"/> when no valid QR-bill can be issued for the invoice.</returns>
    public static EbillPaymentSlip? Resolve(Tenant tenant, Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(invoice);
        if (invoice.Currency is not ("CHF" or "EUR") || invoice.TotalGross <= invoice.TotalPaid)
        {
            return null;
        }

        var account = SwissCreditorAccounts.Derive(tenant, invoice.InvoiceNumber, invoice.Id);
        var creditor = SwissCreditorAddresses.From(tenant);
        return account is null || creditor is null ? null : Slip(account, creditor);
    }

    private static EbillPaymentSlip Slip(SwissCreditorAccount account, SwissQrBillAddress creditor) => new(
        account.Iban,
        account.ReferenceType,
        account.Reference,
        Cut(creditor.Name, NameMaxLength),
        Cut($"{creditor.Street} {creditor.HouseNumber}", NameMaxLength),
        Cut(creditor.PostalCode, PostalCodeMaxLength),
        Cut(creditor.Town, CityMaxLength),
        creditor.Country);

    private static string Cut(string value, int length)
    {
        var trimmed = value.Trim();
        return trimmed.Length > length ? trimmed[..length] : trimmed;
    }
}
