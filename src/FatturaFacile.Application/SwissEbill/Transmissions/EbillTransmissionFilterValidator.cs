// <copyright file="EbillTransmissionFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SwissEbill;
using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Validates the filters (Laravel "ListTransmissionsRequest").
/// </summary>
public sealed class EbillTransmissionFilterValidator : AbstractValidator<EbillTransmissionFilter>
{
    private const int SearchMaxLength = 80;
    private const int MaxPerPage = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillTransmissionFilterValidator"/> class.
    /// </summary>
    public EbillTransmissionFilterValidator()
    {
        _ = RuleFor(f => f.Status)
            .Must(value => EbillTransmissionStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected ebill status is invalid.")
            .When(f => !string.IsNullOrEmpty(f.Status))
            .OverridePropertyName("ebill_status");
        _ = RuleFor(f => f.ChannelType)
            .Must(value => EbillChannelTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected channel type is invalid.")
            .When(f => !string.IsNullOrEmpty(f.ChannelType))
            .OverridePropertyName("channel_type");
        _ = RuleFor(f => f.From)
            .Must(value => Date(value) is not null)
            .WithMessage("The from field must be a date (yyyy-MM-dd).")
            .When(f => !string.IsNullOrEmpty(f.From))
            .OverridePropertyName("from");
        _ = RuleFor(f => f.To)
            .Cascade(CascadeMode.Stop)
            .Must(value => Date(value) is not null)
            .WithMessage("The to field must be a date (yyyy-MM-dd).")
            .Must((filter, value) => Date(filter.From) is not { } from || Date(value) >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(f => !string.IsNullOrEmpty(f.To))
            .OverridePropertyName("to");
        _ = RuleFor(f => f.CustomerId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .When(f => !string.IsNullOrEmpty(f.CustomerId))
            .OverridePropertyName("customer_id");
        _ = RuleFor(f => f.InvoiceId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The invoice id field must be a valid UUID.")
            .When(f => !string.IsNullOrEmpty(f.InvoiceId))
            .OverridePropertyName("invoice_id");
        _ = RuleFor(f => f.Search)
            .MaximumLength(SearchMaxLength)
            .WithMessage("The search field must not be greater than 80 characters.")
            .OverridePropertyName("search");
        _ = RuleFor(f => f.Page)
            .Must(value => Number(value) is >= 1)
            .WithMessage("The page field must be an integer of at least 1.")
            .When(f => !string.IsNullOrEmpty(f.Page))
            .OverridePropertyName("page");
        _ = RuleFor(f => f.PerPage)
            .Must(value => Number(value) is >= 1 and <= MaxPerPage)
            .WithMessage("The per page field must be an integer between 1 and 100.")
            .When(f => !string.IsNullOrEmpty(f.PerPage))
            .OverridePropertyName("per_page");
    }

    /// <summary>
    /// Reads a date filter.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The date, or <see langword="null"/> when empty or not "yyyy-MM-dd".</returns>
    public static DateOnly? Date(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static int? Number(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;
}
