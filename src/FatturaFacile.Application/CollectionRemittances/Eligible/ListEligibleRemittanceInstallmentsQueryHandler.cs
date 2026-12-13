// <copyright file="ListEligibleRemittanceInstallmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Eligible;

/// <summary>Handles <see cref="ListEligibleRemittanceInstallmentsQuery"/>.</summary>
/// <param name="portfolio">The open installments.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="company">The company.</param>
public sealed class ListEligibleRemittanceInstallmentsQueryHandler(
    InstallmentPortfolio portfolio,
    IRepository<BankAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<DirectDebitMandate> mandates,
    CollectionCompany company) : IRequestHandler<ListEligibleRemittanceInstallmentsQuery, IReadOnlyList<EligibleRemittanceInstallmentDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<EligibleRemittanceInstallmentDto>> Handle(ListEligibleRemittanceInstallmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private async Task<BankAccount?> AccountAsync(string? wanted, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(wanted))
        {
            return null;
        }

        var account = Guid.TryParse(wanted, out var id) ? await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return account ?? throw CollectionErrors.BankAccountNotFound();
    }

    private async Task<IReadOnlyList<EligibleRemittanceInstallmentDto>> HandleCoreAsync(ListEligibleRemittanceInstallmentsQuery request, CancellationToken cancellationToken)
    {
        var account = await AccountAsync(request.BankAccountId, cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrEmpty(request.Currency) ? account?.Currency : request.Currency;
        Guid? customer = null;
        if (!string.IsNullOrEmpty(request.CustomerId))
        {
            customer = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : Guid.Empty;
        }

        var open = await portfolio.OpenAsync(customer, currency, Day(request.DueFrom), Day(request.DueTo), installmentId: null, cancellationToken).ConfigureAwait(false);
        var rows = open
            .Where(r => string.IsNullOrEmpty(request.PaymentMethod) || string.Equals(r.Invoice.PaymentMethod, request.PaymentMethod, StringComparison.OrdinalIgnoreCase))
            .Take(Limit)
            .ToList();

        var type = CollectionBatchTypes.All.Contains(request.BatchType, StringComparer.Ordinal) && account is not null ? request.BatchType : null;
        var ids = rows.Select(r => r.Invoice.ContactId).Distinct().ToList();
        var customers = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var active = await mandates.ListAsync(m => ids.Contains(m.CustomerId) && m.Status == MandateStatuses.Active, cancellationToken).ConfigureAwait(false);
        var (country, _) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (type is not null && rows.Count > 0 && !CollectionBatchTypes.For(country).Contains(type, StringComparer.Ordinal))
        {
            throw CollectionErrors.UnsupportedBatch(type, country);
        }

        HashSet<Guid> used = [];
        List<EligibleRemittanceInstallmentDto> result = [];
        foreach (var row in rows)
        {
            var line = type is null
                ? new RemittanceLineCheck([], Mandate: null, DebtorName: null)
                : RemittanceLineCheck.Of(type, customers.GetValueOrDefault(row.Invoice.ContactId), account!.Id, active, used);
            result.Add(new EligibleRemittanceInstallmentDto
            {
                InstallmentId = row.Installment.Id,
                InvoiceId = row.Invoice.Id,
                InvoiceNumber = row.Invoice.InvoiceNumber,
                InvoiceDate = row.Invoice.Date,
                CustomerId = row.Invoice.ContactId,
                DueDate = row.Installment.DueDate,
                Sequence = row.Installment.Sequence,
                Amount = row.Installment.Amount,
                OpenAmount = row.OpenAmount,
                Currency = row.Invoice.Currency,
                PaymentMethod = row.Invoice.PaymentMethod,
                Valid = line.Errors.Count == 0,
                Errors = line.Errors,
                MandateId = line.Mandate?.Id,
                MandateReference = line.Mandate?.UniqueMandateReference,
                CustomerName = line.DebtorName,
            });
        }

        return result;
    }
}
