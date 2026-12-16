// <copyright file="DisposalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The field rules of a disposal and of its preview (Laravel "DisposeAssetRequest").</summary>
public static class DisposalRules
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const decimal MaxPercentage = 100m;
    private const int ReasonLimit = 2000;
    private const int DocumentLimit = 100;
    private const int MaxSpreadYears = 5;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, DisposalFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.OneOf(failures, "disposal_type", fields.DisposalType, Presence.Required, AssetLookups.DisposalTypes);
        AssetRules.DecimalPlaces(failures, "disposed_percentage", fields.DisposedPercentage, 4, 0m, MaxPercentage, minExclusive: true);
        AssetRules.DecimalPlaces(failures, "proceeds_amount", fields.ProceedsAmount, 2, 0m, MaxMoney);
        AssetRules.DecimalPlaces(failures, "disposal_costs", fields.DisposalCosts, 2, 0m, MaxMoney);
        ContractRules.Text(failures, "disposal_document_number", fields.DisposalDocumentNumber, Presence.Optional, DocumentLimit);
        ClmValidation.Whole(failures, "fiscal_gain_spread_years", fields.FiscalGainSpreadYears, Presence.Optional, 1, MaxSpreadYears);
        ContractRules.Text(failures, "reason", fields.Reason, Presence.Optional, ReasonLimit);
    }
}
