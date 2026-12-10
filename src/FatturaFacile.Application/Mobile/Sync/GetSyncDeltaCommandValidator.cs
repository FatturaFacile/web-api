// <copyright file="GetSyncDeltaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Validates <see cref="GetSyncDeltaCommand"/>.
/// </summary>
public sealed class GetSyncDeltaCommandValidator : AbstractValidator<GetSyncDeltaCommand>
{
    /// <summary>The largest page.</summary>
    public const int MaxLimit = 500;

    /// <summary>Initializes a new instance of the <see cref="GetSyncDeltaCommandValidator"/> class.</summary>
    public GetSyncDeltaCommandValidator()
    {
        _ = RuleFor(c => c.Limit)
            .InclusiveBetween(1, MaxLimit)
            .WithMessage("The limit field must be between 1 and 500.")
            .When(c => c.Limit is not null);
        _ = RuleFor(c => c.Cursor)
            .Must(text => MobileSyncCursor.TryDecode(text, out _))
            .WithMessage("The cursor field is invalid.")
            .When(c => c.Cursor is not null);
    }
}
