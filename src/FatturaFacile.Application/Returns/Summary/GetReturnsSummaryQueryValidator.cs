// <copyright file="GetReturnsSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// Validates <see cref="GetReturnsSummaryQuery"/>: the period is written "yyyy-MM-dd" and does not end before it starts.
/// </summary>
public sealed class GetReturnsSummaryQueryValidator : AbstractValidator<GetReturnsSummaryQuery>
{
    /// <summary>The format of a date.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Initializes a new instance of the <see cref="GetReturnsSummaryQueryValidator"/> class.
    /// </summary>
    public GetReturnsSummaryQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .Must(value => TryRead(value, out _))
            .When(q => !string.IsNullOrWhiteSpace(q.From))
            .WithMessage("The from field must match the format Y-m-d.");
        _ = RuleFor(q => q.To)
            .Must(value => TryRead(value, out _))
            .When(q => !string.IsNullOrWhiteSpace(q.To))
            .WithMessage("The to field must match the format Y-m-d.");
        _ = RuleFor(q => q.To)
            .Must((query, value) => TryRead(value, out var to) && TryRead(query.From, out var from) && to >= from)
            .When(q => TryRead(q.From, out _) && TryRead(q.To, out _))
            .WithMessage("The to field must be a date after or equal to from.");
    }

    /// <summary>
    /// Reads a date.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the text is a date of the format.</returns>
    public static bool TryRead(string? value, out DateOnly date) =>
        DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
