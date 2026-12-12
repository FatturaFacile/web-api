// <copyright file="SecondWeighingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="SecondWeighingCommand"/>.
/// </summary>
public sealed class SecondWeighingCommandValidator : AbstractValidator<SecondWeighingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SecondWeighingCommandValidator"/> class.
    /// </summary>
    /// <param name="rules">The weighing rules.</param>
    public SecondWeighingCommandValidator(WeighbridgeTicketRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check((command, failures) => WeighbridgeTicketRules.CheckWeight(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckRecordsAsync(failures, command, vehicleId: null, contactId: null, itemId: null, cancellationToken));
    }
}
