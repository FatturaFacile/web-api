// <copyright file="UpdateTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="UpdateTaskCommand"/>.
/// </summary>
public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateTaskCommandValidator(TaskLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => TaskRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
