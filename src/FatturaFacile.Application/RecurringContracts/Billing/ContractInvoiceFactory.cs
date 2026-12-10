// <copyright file="ContractInvoiceFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Generates the invoice of one billing cycle of a recurring contract (Laravel "PeriodicBillingBatchProcessor::createInvoiceForContract")
/// with the sales invoice engine: the document is dated today, falls due after the days of the payment term of the contract (30
/// without one), carries the contract and the cycle in its notes and has one line per contract line. The engine numbers and issues it.
/// Everything that can be refused is checked before anything is staged. The caller saves.
/// </summary>
/// <param name="terms">The payment terms.</param>
/// <param name="issuer">The invoice engine.</param>
public sealed class ContractInvoiceFactory(IRepository<PaymentTerm> terms, InvoiceIssuer issuer)
{
    /// <summary>The error key of the contracts that cannot be billed.</summary>
    public const string ContractField = "contract";

    private const int DefaultDueDays = 30;

    /// <summary>Creates and issues the invoice of a cycle.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="contractLines">The lines of the contract.</param>
    /// <param name="period">The cycle.</param>
    /// <param name="today">The day of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">The contract has no lines.</exception>
    public Task<Invoice> CreateAsync(RecurringContract contract, IReadOnlyList<RecurringContractLine> contractLines, BillingPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(contractLines);
        ArgumentNullException.ThrowIfNull(period);
        return CreateCoreAsync(contract, contractLines, period, today, cancellationToken);
    }

    private static InvoiceLineDraft Draft(RecurringContractLine line, BillingPeriod period) =>
        new(Window(line.Description, period), line.Quantity, line.UnitPrice, line.TaxRate, line.DiscountPercent)
        {
            ProductId = line.ProductId,
            CompetenceStartDate = period.Start,
            CompetenceEndDate = period.End,
        };

    private static string Window(string description, BillingPeriod period) =>
        $"{description} ({period.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} - {period.End.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})";

    private static string Notes(RecurringContract contract, BillingPeriod period) =>
        $"Recurring contract {contract.ContractNumber} ({contract.Title}) - Period: {period.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} to {period.End.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

    private async Task<Invoice> CreateCoreAsync(RecurringContract contract, IReadOnlyList<RecurringContractLine> contractLines, BillingPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        if (contractLines.Count == 0)
        {
            throw RequestValidationException.ForField(ContractField, $"Contract {contract.ContractNumber} has no lines to bill.");
        }

        var days = DefaultDueDays;
        if (contract.PaymentTermId is { } termId && await terms.GetByIdAsync(termId, cancellationToken).ConfigureAwait(false) is { } term)
        {
            days = term.Days;
        }

        var due = today.AddDays(days);
        var notes = Notes(contract, period);
        IReadOnlyList<InvoiceLineDraft> drafts = [.. contractLines.Select(line => Draft(line, period))];
        await issuer.EnsureRateAsync(contract.Currency, today, cancellationToken).ConfigureAwait(false);
        return await issuer.IssueAsync(
            contract.CustomerId,
            InvoiceTypes.Standard,
            today,
            contract.Currency,
            created => BillingOverrides.None.Apply(created, due, notes),
            drafts,
            cancellationToken).ConfigureAwait(false);
    }
}
