// <copyright file="ListWarrantiesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Returns;
using FluentValidation;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Validates <see cref="ListWarrantiesQuery"/> (the inline rules of Laravel "WarrantyController::index").
/// </summary>
public sealed class ListWarrantiesQueryValidator : AbstractValidator<ListWarrantiesQuery>
{
    /// <summary>The longest search text.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>The most days an expiring filter can look ahead.</summary>
    public const int ExpiringMaxDays = 3650;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListWarrantiesQueryValidator"/> class.
    /// </summary>
    public ListWarrantiesQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(WarrantyStatuses.IsValid).When(q => !string.IsNullOrWhiteSpace(q.Status))
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.ProductId)
            .Must(IsGuid).When(q => !string.IsNullOrWhiteSpace(q.ProductId))
            .WithMessage("The product id field must be a valid UUID.");
        _ = RuleFor(q => q.ContactId)
            .Must(IsGuid).When(q => !string.IsNullOrWhiteSpace(q.ContactId))
            .WithMessage("The contact id field must be a valid UUID.");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength).WithMessage("The search field must not be greater than 100 characters.");
        _ = RuleFor(q => q.Expiring)
            .Must(IsDays).When(q => !string.IsNullOrWhiteSpace(q.Expiring))
            .WithMessage("The expiring field must be a whole number between 1 and 3650.");
        _ = RuleFor(q => q.Expired)
            .Must(IsBoolean).When(q => !string.IsNullOrWhiteSpace(q.Expired))
            .WithMessage("The expired field must be true or false.");
    }

    /// <summary>
    /// Parses the flag of a query string the way Laravel "boolean()" does.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for "1", "true", "on" and "yes".</returns>
    public static bool IsTruthy(string? value) =>
        Matches(value, "1", "true", "on", "yes");

    private static bool IsGuid(string? value) => Guid.TryParse(value, out _);

    private static bool IsDays(string? value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var days) && days is >= 1 and <= ExpiringMaxDays;

    private static bool IsBoolean(string? value) => Matches(value, "1", "0", "true", "false");

    private static bool Matches(string? value, params string[] accepted) =>
        value is not null && accepted.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
}
