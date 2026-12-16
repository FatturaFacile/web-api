// <copyright file="DisposalDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The ledger account codes a disposal falls back to when the category of the asset names none of its own.</summary>
public static class DisposalDefaults
{
    /// <summary>The fixed asset account.</summary>
    public const string AssetCode = "1600";

    /// <summary>The accumulated depreciation account.</summary>
    public const string AccumulatedDepreciationCode = "1650";

    /// <summary>The account that receives the net proceeds.</summary>
    public const string ProceedsCode = "1100";

    /// <summary>The account of the gain and loss on disposal.</summary>
    public const string GainLossCode = "7500";
}
