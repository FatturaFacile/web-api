// <copyright file="DeclareProductionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Mes;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Enums;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="DeclareProductionCommand"/>.</summary>
public sealed class DeclareProductionCommandValidator : AbstractValidator<DeclareProductionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DeclareProductionCommandValidator"/> class.</summary>
    public DeclareProductionCommandValidator()
    {
        this.Check<DeclareProductionCommand>((command, failures) =>
        {
            MesCommandRules.Check(command, failures);
            ContractRules.Amount(failures, "good_quantity", command.GoodQuantity, Presence.Required, 0m, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, "scrap_quantity", command.ScrapQuantity, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            var scrap = command.ScrapQuantity.Value ?? 0m;
            if (command.GoodQuantity.Value is { } good && good + scrap <= 0m)
            {
                ContractRules.Add(failures, "good_quantity", "Declare at least one good or scrapped piece.");
            }

            ContractRules.OneOf(failures, "defect_reason", command.DefectReason, scrap > 0m ? Presence.Required : Presence.Optional, [.. Enum.GetValues<MesDefectReason>().Select(MesWire.ToWire)]);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 500);
        });
    }
}
