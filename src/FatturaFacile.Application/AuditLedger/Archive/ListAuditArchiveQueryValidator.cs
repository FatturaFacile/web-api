// <copyright file="ListAuditArchiveQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// Validates <see cref="ListAuditArchiveQuery"/> (the rules of the Laravel "ListArchivedAuditEntriesRequest").
/// </summary>
public sealed class ListAuditArchiveQueryValidator : AbstractValidator<ListAuditArchiveQuery>
{
    /// <summary>
    /// The largest page of the archive.
    /// </summary>
    public const int MaxLimit = 500;

    private const int MaxOffsetDigits = 12;

    private static readonly string[] Flags = ["1", "0", "true", "false"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListAuditArchiveQueryValidator"/> class.
    /// </summary>
    public ListAuditArchiveQueryValidator()
    {
        _ = RuleFor(q => q.RestoreId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The restore id field must be a valid UUID.")
            .When(q => !string.IsNullOrWhiteSpace(q.RestoreId))
            .OverridePropertyName("restore_id");
        _ = RuleFor(q => q.Cursor)
            .Must(value => value!.Length <= MaxOffsetDigits && value.All(char.IsAsciiDigit))
            .WithMessage("The cursor field format is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Cursor))
            .OverridePropertyName("cursor");
        _ = RuleFor(q => q.Limit)
            .Must(text => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _))
            .WithMessage("The limit field must be an integer.")
            .Must(text => !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value >= 1)
            .WithMessage("The limit field must be at least 1.")
            .Must(text => !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value <= MaxLimit)
            .WithMessage($"The limit field must not be greater than {MaxLimit}.")
            .When(q => !string.IsNullOrWhiteSpace(q.Limit))
            .OverridePropertyName("limit");
        _ = RuleFor(q => q.Verify)
            .Must(value => Flags.Contains(value!.Trim().ToLowerInvariant()))
            .WithMessage("The verify field must be true or false.")
            .When(q => !string.IsNullOrWhiteSpace(q.Verify))
            .OverridePropertyName("verify");
    }
}
