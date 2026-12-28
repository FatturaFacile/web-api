// <copyright file="ListDeliveriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ListDeliveriesQuery"/>.</summary>
public sealed class ListDeliveriesQueryValidator : AbstractValidator<ListDeliveriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDeliveriesQueryValidator"/> class.</summary>
    public ListDeliveriesQueryValidator()
    {
        _ = RuleFor(q => q.Channel).Must(v => IsOneOf(v, CommunicationChannelCodes.All)).OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(q => q.Status).Must(v => IsOneOf(v, DeliveryStatuses.All)).OverridePropertyName("status").WithMessage("Unsupported status.");
        _ = RuleFor(q => q.MessageType).Must(v => IsOneOf(v, DeliveryMessageTypes.All)).OverridePropertyName("message_type").WithMessage("Unsupported message type.");
        _ = RuleFor(q => q.From).Must(v => string.IsNullOrEmpty(v) || Day(v) is not null).OverridePropertyName("from").WithMessage("Use the format yyyy-MM-dd.");
        _ = RuleFor(q => q.To).Must(v => string.IsNullOrEmpty(v) || Day(v) is not null).OverridePropertyName("to").WithMessage("Use the format yyyy-MM-dd.");
        _ = RuleFor(q => q.To).Must((q, v) => Day(v) is not { } to || Day(q.From) is not { } from || to >= from)
            .OverridePropertyName("to").WithMessage("The end day is before the start day.");
    }

    /// <summary>Reads a day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or null.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static bool IsOneOf(string? value, IReadOnlyList<string> allowed) => string.IsNullOrEmpty(value) || allowed.Contains(value, StringComparer.Ordinal);
}
