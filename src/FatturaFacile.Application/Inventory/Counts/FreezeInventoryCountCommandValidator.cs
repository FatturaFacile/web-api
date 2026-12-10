// <copyright file="FreezeInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="FreezeInventoryCountCommand"/>.
/// </summary>
public sealed class FreezeInventoryCountCommandValidator : AbstractValidator<FreezeInventoryCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FreezeInventoryCountCommandValidator"/> class.
    /// </summary>
    /// <param name="users">The users of the tenant.</param>
    public FreezeInventoryCountCommandValidator(IUserDirectory users)
    {
        this.Apply(users, reasonRequired: false);
    }
}
