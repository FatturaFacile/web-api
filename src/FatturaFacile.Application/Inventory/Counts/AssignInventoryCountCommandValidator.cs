// <copyright file="AssignInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="AssignInventoryCountCommand"/>.
/// </summary>
public sealed class AssignInventoryCountCommandValidator : AbstractValidator<AssignInventoryCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssignInventoryCountCommandValidator"/> class.
    /// </summary>
    /// <param name="users">The users of the tenant.</param>
    public AssignInventoryCountCommandValidator(IUserDirectory users)
    {
        this.Apply(users, reasonRequired: false);
    }
}
