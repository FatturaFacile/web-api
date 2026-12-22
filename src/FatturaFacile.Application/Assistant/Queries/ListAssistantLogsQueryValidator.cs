// <copyright file="ListAssistantLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Assistant;
using FluentValidation;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Validates <see cref="ListAssistantLogsQuery"/>.
/// </summary>
public sealed class ListAssistantLogsQueryValidator : AbstractValidator<ListAssistantLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListAssistantLogsQueryValidator"/> class.
    /// </summary>
    public ListAssistantLogsQueryValidator()
    {
        _ = RuleFor(x => x.Outcome)
            .Must(o => string.IsNullOrEmpty(o) || AssistantOutcomes.IsValid(o))
            .WithMessage("The selected outcome is invalid.");

        _ = RuleFor(x => x.UserId)
            .Must(u => string.IsNullOrEmpty(u) || Guid.TryParse(u, out _))
            .WithMessage("The user_id must be a valid UUID.");

        _ = RuleFor(x => x.From)
            .Must(d => string.IsNullOrEmpty(d) || TryParseDate(d, out _))
            .WithMessage("The from date does not match the format Y-m-d.");

        _ = RuleFor(x => x.To)
            .Must(d => string.IsNullOrEmpty(d) || TryParseDate(d, out _))
            .WithMessage("The to date does not match the format Y-m-d.")
            .Must(IsValidDateRange)
            .WithMessage("The to date must be a date after or equal to from.");
    }

    private static bool IsValidDateRange(ListAssistantLogsQuery query, string? to) =>
        !TryParseDate(query.From, out var fromDate)
        || !TryParseDate(to, out var toDate)
        || toDate >= fromDate;

    private static bool TryParseDate(string? value, out DateOnly date)
    {
        if (string.IsNullOrEmpty(value))
        {
            date = default;
            return false;
        }

        return DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
