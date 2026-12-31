// <copyright file="RegisterAccessDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Validates <see cref="RegisterAccessDeviceCommand"/>.</summary>
public sealed class RegisterAccessDeviceCommandValidator : AbstractValidator<RegisterAccessDeviceCommand>
{
    private static readonly string[] Directions = ["in", "out", "both"];

    /// <summary>Initializes a new instance of the <see cref="RegisterAccessDeviceCommandValidator"/> class.</summary>
    public RegisterAccessDeviceCommandValidator()
    {
        _ = RuleFor(x => x.AreaId).NotEmpty().OverridePropertyName("area_id");
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(255).OverridePropertyName("name");
        _ = RuleFor(x => x.Direction).Must(d => d is null || Directions.Contains(d, StringComparer.Ordinal)).OverridePropertyName("direction");
    }
}
