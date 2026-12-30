// <copyright file="SiemRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>The rules of the query string filters.</summary>
public static class SiemRules
{
    /// <summary>An ISO 8601 date or instant.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> IsoDate<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(v => string.IsNullOrEmpty(v) || SiemDates.Parse(v, endOfDay: false) is not null).WithMessage("The value must be a date.");

    /// <summary>A universally unique identifier.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> Identifier<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(v => string.IsNullOrEmpty(v) || Guid.TryParse(v, CultureInfo.InvariantCulture, out _)).WithMessage("The value must be a UUID.");

    /// <summary>An IP address.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> IpAddress<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(v => string.IsNullOrEmpty(v) || IPAddress.TryParse(v, out _)).WithMessage("The value must be an IP address.");

    /// <summary>One of a set of values.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <param name="values">The values.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> OneOf<T>(this IRuleBuilder<T, string?> rule, IReadOnlyList<string> values) =>
        rule.Must(v => string.IsNullOrEmpty(v) || values.Contains(v, StringComparer.Ordinal)).WithMessage("The selected value is invalid.");

    /// <summary>A boolean as a query string writes it.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> Flag<T>(this IRuleBuilder<T, string?> rule) =>
        rule.OneOf(["0", "1", "true", "false"]);

    /// <summary>Validates the page and the page size.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="paging">Reads the paging of the request.</param>
    public static void PagingRules<T>(this AbstractValidator<T> validator, Func<T, SiemPaging> paging)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(paging);
        _ = validator.RuleFor(r => paging(r).Page).Must(v => string.IsNullOrEmpty(v) || (int.TryParse(v, CultureInfo.InvariantCulture, out var n) && n >= 1))
            .WithMessage("The page must be a positive integer.").OverridePropertyName("page");
        _ = validator.RuleFor(r => paging(r).PerPage).Must(v => string.IsNullOrEmpty(v) || (int.TryParse(v, CultureInfo.InvariantCulture, out var n) && n is >= 1 and <= SiemPaging.MaxPerPage))
            .WithMessage("The page size must be between 1 and 100.").OverridePropertyName("per_page");
    }

    /// <summary>Requires the end of a range not to precede its start.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="from">Reads the start.</param>
    /// <param name="to">Reads the end.</param>
    public static void RangeRules<T>(this AbstractValidator<T> validator, Func<T, string?> from, Func<T, string?> to)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        _ = validator.RuleFor(r => from(r)).IsoDate().OverridePropertyName("from");
        _ = validator.RuleFor(r => to(r)).IsoDate().OverridePropertyName("to");
        _ = validator.RuleFor(r => to(r))
            .Must((r, v) => SiemDates.Parse(from(r), endOfDay: false) is not { } start || SiemDates.Parse(v, endOfDay: true) is not { } end || end >= start)
            .WithMessage("The end must not precede the start.").OverridePropertyName("to");
    }
}
