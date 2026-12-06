// <copyright file="ReceivablesFilterValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The base of the query validators that carry <see cref="ReceivablesFilter"/>: the rules of Laravel "ReceivablesQueryRequest".
/// </summary>
/// <typeparam name="T">The validated query.</typeparam>
public abstract class ReceivablesFilterValidator<T> : AbstractValidator<T>
{
    private static readonly string[] DocumentTypes = ["invoice", "debit_note"];
    private static readonly string[] Statuses = ["open", "partially_paid", "paid", "overdue", "disputed", "written_off"];
    private static readonly string[] Booleans = ["1", "0", "true", "false"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceivablesFilterValidator{T}"/> class.
    /// </summary>
    /// <param name="filter">Reads the filter of the query.</param>
    /// <param name="contacts">The contact repository (tenant scoped).</param>
    protected ReceivablesFilterValidator(Func<T, ReceivablesFilter> filter, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(contacts);
        _ = When(q => filter(q).CustomerId is not null, () =>
            RuleFor(q => filter(q).CustomerId)
                .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected customer id is invalid.")
                .OverridePropertyName("customer_id"));
        Member(q => filter(q).Currency, "currency", value => value.Trim().Length == 3, "The currency field must be 3 characters.");
        Member(q => filter(q).Status, "status", value => Statuses.Contains(value, StringComparer.Ordinal), "The selected status is invalid.");
        Member(q => filter(q).DocumentType, "document_type", value => DocumentTypes.Contains(value, StringComparer.Ordinal), "The selected document type is invalid.");
        Member(q => filter(q).Bucket, "bucket", value => value.Length <= 20, "The bucket field must not be greater than 20 characters.");
        Member(q => filter(q).OpenOnly, "open_only", value => Booleans.Contains(value, StringComparer.OrdinalIgnoreCase), "The open only field must be true or false.");
        Range(filter, "due_from", "due_to", f => f.DueFrom, f => f.DueTo);
        Range(filter, "issued_from", "issued_to", f => f.IssuedFrom, f => f.IssuedTo);
        Range(filter, "value_from", "value_to", f => f.ValueFrom, f => f.ValueTo);
        Range(filter, "from", "to", f => f.From, f => f.To);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static bool EndsAfterStart(string? from, string? to)
    {
        var start = ReceivablesFilterParser.Day(from);
        var end = ReceivablesFilterParser.Day(to);
        return start is null || end is null || end >= start;
    }

    private void Member(Func<T, string?> read, string name, Func<string, bool> accepts, string message)
    {
        _ = RuleFor(q => read(q))
            .Must(value => accepts(value!))
            .WithMessage(message)
            .When(q => !string.IsNullOrWhiteSpace(read(q)))
            .OverridePropertyName(name);
    }

    private void Range(Func<T, ReceivablesFilter> filter, string fromName, string toName, Func<ReceivablesFilter, string?> from, Func<ReceivablesFilter, string?> to)
    {
        Member(q => from(filter(q)), fromName, value => ReceivablesFilterParser.Day(value) is not null, "The " + Label(fromName) + " field must be a valid date.");
        Member(q => to(filter(q)), toName, value => ReceivablesFilterParser.Day(value) is not null, "The " + Label(toName) + " field must be a valid date.");
        _ = RuleFor(q => to(filter(q)))
            .Must((q, _) => EndsAfterStart(from(filter(q)), to(filter(q))))
            .WithMessage("The " + Label(toName) + " field must be a date after or equal to " + Label(fromName) + ".")
            .OverridePropertyName(toName);
    }
}
