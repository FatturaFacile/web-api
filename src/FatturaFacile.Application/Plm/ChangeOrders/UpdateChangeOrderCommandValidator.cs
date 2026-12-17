// <copyright file="UpdateChangeOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates the form.</summary>
public sealed class UpdateChangeOrderCommandValidator : AbstractValidator<UpdateChangeOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateChangeOrderCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateChangeOrderCommandValidator(ChangeOrderReferences references)
    {
        this.Check((command, failures) => ChangeOrderRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
