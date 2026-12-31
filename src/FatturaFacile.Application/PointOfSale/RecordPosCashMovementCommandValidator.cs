// <copyright file="RecordPosCashMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="RecordPosCashMovementCommand"/>.</summary>
public sealed class RecordPosCashMovementCommandValidator : AbstractValidator<RecordPosCashMovementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordPosCashMovementCommandValidator"/> class.</summary>
    public RecordPosCashMovementCommandValidator()
    {
        _ = RuleFor(c => c.ClientOfflineUuid).NotEmpty().OverridePropertyName("client_offline_uuid");
        _ = RuleFor(c => c.Type).Must(v => v is not null && PosCashMovementTypes.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("type");
        _ = RuleFor(c => c.Amount).NotNull().GreaterThanOrEqualTo(0.01m).LessThanOrEqualTo(9_999_999m).OverridePropertyName("amount");
        _ = RuleFor(c => c.Reason).MaximumLength(255).OverridePropertyName("reason");
        _ = RuleFor(c => c.Reference).MaximumLength(120).OverridePropertyName("reference");
    }
}
