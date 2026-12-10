// <copyright file="AuditFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Domain.AuditLedger;
using FluentValidation;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The base of the validators of the search and of the export of the audit ledger, with the rules they share (the Laravel
/// "ValidatesAuditWindow" trait): the days, a window of at most 366 days and the filters.
/// </summary>
/// <typeparam name="T">The validated request.</typeparam>
public abstract class AuditFilterValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Adds the rules of the filters.
    /// </summary>
    /// <param name="select">Reads the filters of a request.</param>
    /// <param name="windowRequired">Whether the days are mandatory.</param>
    protected void AddFilterRules(Func<T, AuditFilterInput> select, bool windowRequired)
    {
        ArgumentNullException.ThrowIfNull(select);
        AddDay(x => select(x).From, "from", windowRequired);
        AddDay(x => select(x).To, "to", windowRequired);
        _ = RuleFor(x => select(x).To)
            .Must((request, to) => !AuditFilterInput.TryParseDay(to, out var end) || !AuditFilterInput.TryParseDay(select(request).From, out var start) || end >= start)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(x => !string.IsNullOrWhiteSpace(select(x).To) && !string.IsNullOrWhiteSpace(select(x).From))
            .OverridePropertyName("to");
        _ = RuleFor(x => select(x).To)
            .Must((request, to) => !AuditFilterInput.TryParseDay(to, out var end) || !AuditFilterInput.TryParseDay(select(request).From, out var start) || end < start || end.DayNumber - start.DayNumber <= AuditExport.MaxWindowDays)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The date range cannot exceed {AuditExport.MaxWindowDays} days."))
            .When(x => !string.IsNullOrWhiteSpace(select(x).To) && !string.IsNullOrWhiteSpace(select(x).From))
            .OverridePropertyName("to");
        AddMax(x => select(x).Actor, "actor", 120);
        AddMax(x => select(x).Action, "action", 50);
        AddMax(x => select(x).ResourceType, "resource_type", 120);
        _ = RuleFor(x => select(x).CompanyId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The company id field must be a valid UUID.")
            .When(x => !string.IsNullOrWhiteSpace(select(x).CompanyId))
            .OverridePropertyName("company_id");
        _ = RuleFor(x => select(x).Channel)
            .Must(value => AuditFilterInput.Channels.Contains(value!.Trim(), StringComparer.Ordinal))
            .WithMessage("The selected channel is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(select(x).Channel))
            .OverridePropertyName("channel");
        _ = RuleFor(x => select(x).Category)
            .Must(value => AuditCategories.IsKnown(value!.Trim()))
            .WithMessage("The selected category is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(select(x).Category))
            .OverridePropertyName("category");
        _ = RuleFor(x => select(x).Ip)
            .Must(AuditIp.IsValid)
            .WithMessage("The ip field must be a valid IP address.")
            .When(x => !string.IsNullOrWhiteSpace(select(x).Ip))
            .OverridePropertyName("ip");
    }

    private void AddDay(Expression<Func<T, string?>> property, string name, bool required)
    {
        var read = property.Compile();
        if (required)
        {
            _ = RuleFor(property)
                .NotEmpty()
                .WithMessage($"The {name} field is required.")
                .OverridePropertyName(name);
        }

        _ = RuleFor(property)
            .Must(text => AuditFilterInput.TryParseDay(text, out _))
            .WithMessage($"The {name} field must match the format {AuditFilterInput.DayFormat}.")
            .When(x => !string.IsNullOrWhiteSpace(read(x)))
            .OverridePropertyName(name);
    }

    private void AddMax(Expression<Func<T, string?>> property, string name, int length) =>
        _ = RuleFor(property)
            .MaximumLength(length)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The {name.Replace('_', ' ')} field must not be greater than {length} characters."))
            .OverridePropertyName(name);
}
