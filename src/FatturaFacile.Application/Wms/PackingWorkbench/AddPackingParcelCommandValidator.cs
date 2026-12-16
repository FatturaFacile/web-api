// <copyright file="AddPackingParcelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="AddPackingParcelCommand"/>.</summary>
public sealed class AddPackingParcelCommandValidator : AbstractValidator<AddPackingParcelCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddPackingParcelCommandValidator"/> class.</summary>
    /// <param name="lookups">The checks that need the database.</param>
    public AddPackingParcelCommandValidator(PackingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => ContractRules.Text(failures, "packaging_type_code", command.PackagingTypeCode, Presence.Optional, 40));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckPackagingAsync(failures, command.PackagingTypeCode, cancellationToken));
    }
}
