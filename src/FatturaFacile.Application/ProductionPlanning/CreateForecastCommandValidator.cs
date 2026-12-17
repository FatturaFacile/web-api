// <copyright file="CreateForecastCommandValidator.cs" company="Fattura Facile">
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

/// <summary>Validates <see cref="CreateForecastCommand"/>.</summary>
public sealed class CreateForecastCommandValidator : AbstractValidator<CreateForecastCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateForecastCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    public CreateForecastCommandValidator(IRepository<ManufacturingItem> items)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.MfgItemId.Value is { } id && await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "mfg_item_id");
            }
        });
    }

    private static void Fields(CreateForecastCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
        _ = ContractRules.Filled(failures, "forecast_date", command.ForecastDate, Presence.Required);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 1000);
    }
}
