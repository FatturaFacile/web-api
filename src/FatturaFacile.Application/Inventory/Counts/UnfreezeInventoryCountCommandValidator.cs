// <copyright file="UnfreezeInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="UnfreezeInventoryCountCommand"/>.
/// </summary>
public sealed class UnfreezeInventoryCountCommandValidator : AbstractValidator<UnfreezeInventoryCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnfreezeInventoryCountCommandValidator"/> class.
    /// </summary>
    /// <param name="users">The users of the tenant.</param>
    public UnfreezeInventoryCountCommandValidator(IUserDirectory users)
    {
        this.Apply(users, reasonRequired: true);
    }
}
