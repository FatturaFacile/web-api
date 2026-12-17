// <copyright file="CreateEdgeGatewayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>Validates a new gateway.</summary>
public sealed class CreateEdgeGatewayCommandValidator : AbstractValidator<CreateEdgeGatewayCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateEdgeGatewayCommandValidator"/> class.</summary>
    public CreateEdgeGatewayCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
    }
}
