// <copyright file="DebtorReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Writes the line of a receivable from the invoice, the customer, its address and its mandate.</summary>
/// <param name="addresses">The addresses of the contacts.</param>
public sealed class DebtorReader(IRepository<ContactAddress> addresses)
{
    /// <summary>Writes a line.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="address">The address.</param>
    /// <param name="mandate">The mandate of a direct debit.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="endToEndId">The reference.</param>
    /// <returns>The line.</returns>
    public static RemittanceLine Line(Invoice invoice, Contact? customer, ContactAddress? address, DirectDebitMandate? mandate, decimal amount, DateOnly dueDate, string endToEndId)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var iban = mandate?.DebtorIban ?? IbanValidator.Normalize(customer?.Iban);
        var abiCab = CollectionIdentifiers.AbiCab(iban);
        var fiscalId = new[] { customer?.VatNumber, customer?.FiscalCode, customer?.UidNumber }.FirstOrDefault(v => !string.IsNullOrEmpty(v));
        return new RemittanceLine
        {
            EndToEndId = endToEndId,
            Amount = amount,
            DueDate = dueDate,
            DebtorName = mandate?.DebtorName ?? customer?.DisplayName ?? string.Empty,
            DebtorFiscalId = fiscalId?.ToUpperInvariant() ?? string.Empty,
            DebtorIban = iban,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = invoice.Date,
            DebtorBic = mandate?.DebtorBic,
            DebtorStreet = address is null ? string.Empty : $"{address.Street} {address.HouseNumber}".Trim(),
            DebtorPostalCode = address?.PostalCode ?? string.Empty,
            DebtorCity = address?.City ?? string.Empty,
            DebtorProvince = address?.StateCanton ?? string.Empty,
            DebtorCountry = address?.Country ?? customer?.Country ?? "IT",
            DebtorAbi = abiCab?.Abi,
            DebtorCab = abiCab?.Cab,
            MandateReference = mandate?.UniqueMandateReference,
            MandateSignedAt = mandate?.SignedAt,
            SequenceType = mandate?.SequenceType,
            Scheme = mandate?.SchemeType,
        };
    }

    /// <summary>Reads the preferred address of each customer.</summary>
    /// <param name="customerIds">The customers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The addresses by customer.</returns>
    public async Task<IReadOnlyDictionary<Guid, ContactAddress>> AddressesAsync(IReadOnlyList<Guid> customerIds, CancellationToken cancellationToken) =>
        (await addresses.ListAsync(a => customerIds.Contains(a.ContactId), cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.ContactId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).First());
}
