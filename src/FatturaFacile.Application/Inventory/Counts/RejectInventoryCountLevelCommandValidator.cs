// <copyright file="RejectInventoryCountLevelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="RejectInventoryCountLevelCommand"/>.
/// </summary>
public sealed class RejectInventoryCountLevelCommandValidator : AbstractValidator<RejectInventoryCountLevelCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectInventoryCountLevelCommandValidator"/> class.
    /// </summary>
    /// <param name="users">The users of the tenant.</param>
    public RejectInventoryCountLevelCommandValidator(IUserDirectory users)
    {
        this.Apply(users, reasonRequired: true);
    }
}
