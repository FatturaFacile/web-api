// <copyright file="UpdateNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Validates <see cref="UpdateNcrCommand"/>.</summary>
public sealed class UpdateNcrCommandValidator : AbstractValidator<UpdateNcrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateNcrCommandValidator"/> class.</summary>
    public UpdateNcrCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, Presence.RequiredWhenSent, 190);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 4000);
            ContractRules.OneOf(failures, "severity", command.Severity, Presence.RequiredWhenSent, QualityVocabulary.Severities);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.RequiredWhenSent, 0m, NcrRules.MaxQuantity);
            ContractRules.Text(failures, "unit", command.Unit, Presence.Optional, 20);
            ContractRules.Amount(failures, "unit_cost", command.UnitCost, Presence.RequiredWhenSent, 0m, NcrRules.MaxAmount);
            NcrRules.Currency(failures, command.Currency);
            NcrRules.Costs(failures, command);
        });
    }
}
