// <copyright file="UpdateItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Validates the changes of an item.</summary>
public sealed class UpdateItemCommandValidator : AbstractValidator<UpdateItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateItemCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateItemCommandValidator(ItemReferences references)
    {
        this.Check((command, failures) => ItemRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
