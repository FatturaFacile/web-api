// <copyright file="CreateChangeOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates the form.</summary>
public sealed class CreateChangeOrderCommandValidator : AbstractValidator<CreateChangeOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChangeOrderCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateChangeOrderCommandValidator(ChangeOrderReferences references)
    {
        this.Check((command, failures) => ChangeOrderRules.Check(failures, command, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
