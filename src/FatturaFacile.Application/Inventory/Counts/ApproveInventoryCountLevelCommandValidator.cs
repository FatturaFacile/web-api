// <copyright file="ApproveInventoryCountLevelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="ApproveInventoryCountLevelCommand"/>.
/// </summary>
public sealed class ApproveInventoryCountLevelCommandValidator : AbstractValidator<ApproveInventoryCountLevelCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveInventoryCountLevelCommandValidator"/> class.
    /// </summary>
    /// <param name="users">The users of the tenant.</param>
    public ApproveInventoryCountLevelCommandValidator(IUserDirectory users)
    {
        this.Apply(users, reasonRequired: false);
    }
}
