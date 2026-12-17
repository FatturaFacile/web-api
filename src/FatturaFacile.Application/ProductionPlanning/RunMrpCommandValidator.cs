// <copyright file="RunMrpCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Validates <see cref="RunMrpCommand"/>: a horizon of at most two years.</summary>
public sealed class RunMrpCommandValidator : AbstractValidator<RunMrpCommand>
{
    private const int MaxItems = 5000;

    private static readonly string[] RunTypes = ["regenerative", "net_change"];

    /// <summary>Initializes a new instance of the <see cref="RunMrpCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    public RunMrpCommandValidator(IRepository<ManufacturingItem> items)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ItemIds.Value is not { Count: > 0 and <= MaxItems } given)
            {
                return;
            }

            var ids = given.Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty).Distinct().ToList();
            var known = await items.CountAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
            if (ids.Count != given.Count || known != ids.Count)
            {
                MasterDataRules.Invalid(failures, "item_ids");
            }
        });
    }

    private static void Fields(RunMrpCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "horizon_start_date", command.HorizonStartDate, Presence.Required);
        _ = ContractRules.Filled(failures, "horizon_end_date", command.HorizonEndDate, Presence.Required);
        if (command.HorizonStartDate.Value is { } from && command.HorizonEndDate.Value is { } to && (to < from || to > from.AddYears(2)))
        {
            MasterDataRules.Invalid(failures, "horizon_end_date");
        }

        ContractRules.OneOf(failures, "run_type", command.RunType, Presence.Optional, RunTypes);
        if (command.ItemIds.Value is { Count: > MaxItems })
        {
            MasterDataRules.Invalid(failures, "item_ids");
        }
    }
}
