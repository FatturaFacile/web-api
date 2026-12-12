// <copyright file="BuildPalletsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Validates a build.
/// </summary>
public sealed class BuildPalletsCommandValidator : AbstractValidator<BuildPalletsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BuildPalletsCommandValidator"/> class.
    /// </summary>
    /// <param name="rules">The criteria rules.</param>
    /// <param name="bins">The bins.</param>
    public BuildPalletsCommandValidator(PalletCriteriaRules rules, IRepository<WarehouseBin> bins)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(bins);
        this.Check((command, failures) => PalletCriteriaRules.Check(failures, command.Criteria));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await rules.CheckReferencesAsync(failures, command.Criteria, cancellationToken).ConfigureAwait(false);
            if (command.BinId.Value is { } bin && !await bins.AnyAsync(b => b.Id == bin, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bin_id", "The selected bin id is invalid.");
            }
        });
    }
}
