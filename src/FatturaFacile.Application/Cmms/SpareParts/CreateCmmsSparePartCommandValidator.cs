// <copyright file="CreateCmmsSparePartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Validates <see cref="CreateCmmsSparePartCommand"/>.</summary>
public sealed class CreateCmmsSparePartCommandValidator : AbstractValidator<CreateCmmsSparePartCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCmmsSparePartCommandValidator"/> class.</summary>
    public CreateCmmsSparePartCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CmmsSparePartRules.Check(failures, command);
            if (command.AssetId is null)
            {
                ContractRules.Add(failures, "asset_id", "The asset field is required.");
            }

            if (command.ProductId is null)
            {
                ContractRules.Add(failures, "product_id", "The product field is required.");
            }
        });
    }
}
