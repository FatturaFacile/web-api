// <copyright file="SetConnectorMaintenanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="SetConnectorMaintenanceCommand"/>.</summary>
public sealed class SetConnectorMaintenanceCommandValidator : AbstractValidator<SetConnectorMaintenanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetConnectorMaintenanceCommandValidator"/> class.</summary>
    public SetConnectorMaintenanceCommandValidator()
    {
        _ = RuleFor(c => c.Maintenance).NotNull().OverridePropertyName("maintenance");
        _ = RuleFor(c => c.Message).MaximumLength(255).OverridePropertyName("message");
    }
}
