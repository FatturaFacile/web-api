// <copyright file="AssignPickingWaveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="AssignPickingWaveCommand"/>.</summary>
public sealed class AssignPickingWaveCommandValidator : AbstractValidator<AssignPickingWaveCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignPickingWaveCommandValidator"/> class.</summary>
    /// <param name="carts">The carts.</param>
    public AssignPickingWaveCommandValidator(IRepository<PickingCart> carts)
    {
        ArgumentNullException.ThrowIfNull(carts);
        this.Check((command, failures) =>
        {
            if (command.UserId is null && command.CartId is null)
            {
                ContractRules.Add(failures, "user_id", "The user id field is required when cart id is not present.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.CartId is { } id && !await carts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "cart_id", "The selected cart id is invalid.");
            }
        });
    }
}
