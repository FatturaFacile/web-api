// <copyright file="UpdateConsortiumMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium member command validator.</summary>
public sealed class UpdateConsortiumMemberCommandValidator : AbstractValidator<UpdateConsortiumMemberCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateConsortiumMemberCommandValidator"/> class.</summary>
    public UpdateConsortiumMemberCommandValidator()
    {
        _ = RuleFor(c => c.SharePct).InclusiveBetween(0m, 100m);
    }
}
