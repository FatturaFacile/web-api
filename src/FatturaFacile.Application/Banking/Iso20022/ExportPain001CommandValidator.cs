// <copyright file="ExportPain001CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Validates <see cref="ExportPain001Command"/> with the rules of Laravel "ExportPain001Request": 1 to 500 distinct ids of
/// existing supplier invoices, a version of 03 or 09, a scheme of it or ch, an execution date that is not in the past and an
/// existing bank account.
/// </summary>
public sealed class ExportPain001CommandValidator : AbstractValidator<ExportPain001Command>
{
    /// <summary>
    /// The largest number of invoices of one file.
    /// </summary>
    public const int MaxInvoices = 500;

    private static readonly string[] Versions = [Pain001Builder.Version03, Pain001Builder.Version09];
    private static readonly string[] Schemes = [Pain001Builder.SchemeIt, Pain001Builder.SchemeCh];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportPain001CommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The supplier invoice repository.</param>
    /// <param name="accounts">The bank account repository.</param>
    /// <param name="calendar">The calendar of the tenant (the execution date cannot be in the past).</param>
    public ExportPain001CommandValidator(IRepository<PassiveInvoice> invoices, IRepository<BankAccount> accounts, ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(calendar);
        _ = RuleFor(c => c.InvoiceIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The invoice ids field is required.")
            .Must(ids => ids!.Count >= 1)
            .WithMessage("The invoice ids field must have at least 1 items.")
            .Must(ids => ids!.Count <= MaxInvoices)
            .WithMessage("The invoice ids field must not have more than 500 items.")
            .OverridePropertyName("invoice_ids")
            .CustomAsync(InvoiceChecker(invoices));
        _ = When(c => c.Version is not null, () =>
            RuleFor(c => c.Version)
                .Must(version => Versions.Contains(version, StringComparer.Ordinal))
                .WithMessage("The selected version is invalid.")
                .OverridePropertyName("version"));
        _ = When(c => c.Scheme is not null, () =>
            RuleFor(c => c.Scheme)
                .Must(scheme => Schemes.Contains(scheme, StringComparer.Ordinal))
                .WithMessage("The selected scheme is invalid.")
                .OverridePropertyName("scheme"));
        _ = When(c => c.ExecutionDate is not null, () =>
            RuleFor(c => c.ExecutionDate)
                .MustAsync(async (date, cancellationToken) => date >= await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
                .WithMessage("The execution date field must be a date after or equal to today.")
                .OverridePropertyName("execution_date"));
        _ = When(c => c.BankAccountId is not null, () =>
            RuleFor(c => c.BankAccountId)
                .MustAsync(async (id, cancellationToken) => await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected bank account id is invalid.")
                .OverridePropertyName("bank_account_id"));
    }

    private static Func<IReadOnlyList<string>?, ValidationContext<ExportPain001Command>, CancellationToken, Task> InvoiceChecker(IRepository<PassiveInvoice> invoices) =>
        async (ids, context, cancellationToken) =>
        {
            var parsed = new Dictionary<int, Guid>();
            var seen = new HashSet<Guid>();
            for (var index = 0; index < ids!.Count; index++)
            {
                var key = "invoice_ids." + index.ToString(CultureInfo.InvariantCulture);
                if (!Guid.TryParse(ids[index], out var id))
                {
                    context.AddFailure(key, $"The invoice_ids.{index.ToString(CultureInfo.InvariantCulture)} field must be a valid UUID.");
                }
                else if (!seen.Add(id))
                {
                    context.AddFailure(key, $"The invoice_ids.{index.ToString(CultureInfo.InvariantCulture)} field has a duplicate value.");
                }
                else
                {
                    parsed[index] = id;
                }
            }

            var wanted = parsed.Values.ToList();
            var known = (await invoices.ListAsync(i => wanted.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(static i => i.Id).ToHashSet();
            foreach (var index in parsed.Where(p => !known.Contains(p.Value)).Select(static p => p.Key))
            {
                context.AddFailure("invoice_ids." + index.ToString(CultureInfo.InvariantCulture), $"The selected invoice_ids.{index.ToString(CultureInfo.InvariantCulture)} is invalid.");
            }
        };
}
