// <copyright file="TransferAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="TransferAssetCommand"/> (Laravel "TransferAssetRequest").</summary>
public sealed class TransferAssetCommandValidator : AbstractValidator<TransferAssetCommand>
{
    private const int ReasonLimit = 1000;

    /// <summary>Initializes a new instance of the <see cref="TransferAssetCommandValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public TransferAssetCommandValidator(LifecycleReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            var none = command.ToLocationId.Value is null && command.ToCustodianId.Value is null && command.ToProjectId.Value is null && command.ToCostCenterId.Value is null;
            if (none)
            {
                ContractRules.Add(failures, "to_location_id", "The to location id field is required when none of to custodian id / to project id / to cost center id are present.");
            }

            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonLimit);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
