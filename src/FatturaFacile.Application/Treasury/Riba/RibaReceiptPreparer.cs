// <copyright file="RibaReceiptPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Checks the receipts of a new Ri.Ba. batch against their invoices and customers (Laravel "RibaService::prepared"): the invoice must be
/// collectable, the amount must fit what is still open once the receipts that wait for an outcome are counted, and the customer needs a
/// tax code, a full address and the ABI and CAB of its bank.
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The addresses of the customers.</param>
/// <param name="receipts">The Ri.Ba. receipts.</param>
/// <param name="batches">The payment batches.</param>
public sealed partial class RibaReceiptPreparer(
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<RibaReceipt> receipts,
    IRepository<PaymentBatch> batches)
{
    private const int NameMaxLength = 255;
    private const int CityMaxLength = 100;
    private const int TaxCodeMaxLength = 16;
    private const int PostalCodeLength = 5;
    private const int BankCodeLength = 5;

    [GeneratedRegex(@"^IT", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianPrefix { get; }

    /// <summary>
    /// Prepares the receipts of a batch.
    /// </summary>
    /// <param name="inputs">The receipts as they were sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipts, in the order they were sent.</returns>
    /// <exception cref="FieldRuleViolationException">A receipt cannot be collected by Ri.Ba.</exception>
    public Task<IReadOnlyList<PreparedRibaReceipt>> PrepareAsync(IReadOnlyList<RibaReceiptInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return PrepareCoreAsync(inputs, cancellationToken);
    }

    private static string TaxCodeOf(Contact contact)
    {
        var code = string.IsNullOrWhiteSpace(contact.FiscalCode) ? contact.VatNumber : contact.FiscalCode;
        return ItalianPrefix.Replace(code ?? string.Empty, string.Empty);
    }

    private static string Truncate(string value, int length) => value.Length <= length ? value : value[..length];

    private static (string Abi, string Cab) DebtorBank(Contact contact, RibaReceiptInput input)
    {
        var coordinates = RibaBankCoordinates.From(contact.Iban);
        var abi = input.DebtorAbi ?? coordinates?.Abi ?? string.Empty;
        var cab = input.DebtorCab ?? coordinates?.Cab ?? string.Empty;
        return IsBankCode(abi) && IsBankCode(cab) ? (abi, cab) : throw RibaErrors.DebtorBank(contact.DisplayName);
    }

    private static bool IsBankCode(string code) => code.Length == BankCodeLength && code.All(char.IsAsciiDigit);

    private static bool IsComplete(string taxCode, [NotNullWhen(true)] ContactAddress? address) =>
        taxCode.Length is > 0 and <= TaxCodeMaxLength && address?.PostalCode.Length == PostalCodeLength;

    private async Task<decimal> CommittedAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var open = await receipts.ListAsync(r => r.InvoiceId == invoiceId && (r.Status == RibaReceiptStatuses.Pending || r.Status == RibaReceiptStatuses.Presented), cancellationToken).ConfigureAwait(false);
        if (open.Count == 0)
        {
            return 0m;
        }

        var batchIds = open.Select(r => r.PaymentBatchId).Distinct().ToList();
        var ended = (await batches.ListAsync(b => batchIds.Contains(b.Id) && b.Status == PaymentBatchStatuses.Rejected, cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        return open.Where(r => !ended.Contains(r.PaymentBatchId)).Sum(r => r.Amount);
    }

    private async Task<IReadOnlyList<PreparedRibaReceipt>> PrepareCoreAsync(IReadOnlyList<RibaReceiptInput> inputs, CancellationToken cancellationToken)
    {
        var prepared = new List<PreparedRibaReceipt>(inputs.Count);
        foreach (var input in inputs)
        {
            prepared.Add(await PrepareOneAsync(input, cancellationToken).ConfigureAwait(false));
        }

        return prepared;
    }

    private async Task<PreparedRibaReceipt> PrepareOneAsync(RibaReceiptInput input, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(input.InvoiceId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RibaErrors.InvoiceNotCollectable(input.InvoiceId.Value.ToString());
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        if (invoice.IsProforma || contact is null)
        {
            throw RibaErrors.InvoiceNotCollectable(invoice.InvoiceNumber);
        }

        var outstanding = DocumentTotalsCalculator.Round(invoice.OutstandingAmount);
        var committed = await CommittedAsync(invoice.Id, cancellationToken).ConfigureAwait(false);
        var amount = DocumentTotalsCalculator.Round(input.Amount ?? (outstanding - committed));
        if (amount <= 0m || committed + amount > outstanding)
        {
            throw RibaErrors.AmountAboveOpen(invoice.InvoiceNumber);
        }

        var (abi, cab) = DebtorBank(contact, input);
        var address = (await addresses.ListAsync(a => a.ContactId == contact.Id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.CreatedAt).FirstOrDefault();
        var taxCode = TaxCodeOf(contact);
        return IsComplete(taxCode, address)
            ? new PreparedRibaReceipt(
                invoice,
                contact.Id,
                (contact.Iban ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal),
                input.DueDate!.Value,
                amount,
                Truncate(contact.DisplayName, NameMaxLength),
                taxCode,
                Truncate(string.Join(' ', new[] { address.Street, address.HouseNumber }.Where(p => !string.IsNullOrWhiteSpace(p))), NameMaxLength),
                address.PostalCode,
                Truncate(string.Join(' ', new[] { address.City, address.StateCanton }.Where(p => !string.IsNullOrWhiteSpace(p))), CityMaxLength),
                abi,
                cab)
            : throw RibaErrors.DebtorIncomplete(invoice.InvoiceNumber);
    }
}
