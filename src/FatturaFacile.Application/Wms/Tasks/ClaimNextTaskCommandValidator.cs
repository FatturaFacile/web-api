// <copyright file="ClaimNextTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="ClaimNextTaskCommand"/>.
/// </summary>
public sealed class ClaimNextTaskCommandValidator : AbstractValidator<ClaimNextTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ClaimNextTaskCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public ClaimNextTaskCommandValidator(TaskLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckWarehouseAsync(failures, command.WarehouseId.Value, cancellationToken));
    }
}
