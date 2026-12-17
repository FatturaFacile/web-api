// <copyright file="CreateRoutingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Validates a new routing.</summary>
public sealed class CreateRoutingCommandValidator : AbstractValidator<CreateRoutingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRoutingCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateRoutingCommandValidator(RoutingReferences references)
    {
        this.Check((command, failures) => RoutingRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
