// <copyright file="UpdateAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Validates <see cref="UpdateAssetCommand"/>.</summary>
public sealed class UpdateAssetCommandValidator : AbstractValidator<UpdateAssetCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="UpdateAssetCommandValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public UpdateAssetCommandValidator(AssetReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.RequiredWhenSent, 255);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, 100);
            ContractRules.Text(failures, "barcode_tag", command.BarcodeTag, Presence.Optional, 100);
            ContractRules.OneOf(failures, "condition", command.Condition, Presence.RequiredWhenSent, AssetLookups.Conditions);
            _ = ContractRules.Filled(failures, "replacement_cost", command.ReplacementCost, Presence.RequiredWhenSent);
            AssetRules.DecimalPlaces(failures, "replacement_cost", command.ReplacementCost, 2, 0m, MaxMoney);
            ContractRules.Text(failures, "warranty_provider", command.WarrantyProvider, Presence.Optional, 150);
            ContractRules.Text(failures, "insurance_provider", command.InsuranceProvider, Presence.Optional, 150);
            ContractRules.Text(failures, "insurance_policy_number", command.InsurancePolicyNumber, Presence.Optional, 100);
            AssetRules.DecimalPlaces(failures, "insured_value", command.InsuredValue, 2, 0m, MaxMoney);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckClassAsync(failures, command.AssetClassId.Value, cancellationToken));
    }
}
