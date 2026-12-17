// <copyright file="UpdateRoutingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Validates a routing change.</summary>
public sealed class UpdateRoutingCommandValidator : AbstractValidator<UpdateRoutingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRoutingCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateRoutingCommandValidator(RoutingReferences references)
    {
        this.Check((command, failures) => RoutingRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
