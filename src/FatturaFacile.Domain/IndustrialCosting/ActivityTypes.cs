// <copyright file="ActivityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The kinds of activity of an activity pool.</summary>
public static class ActivityTypes
{
    /// <summary>Machine setup.</summary>
    public const string MachineSetup = "MachineSetup";

    /// <summary>Quality inspection.</summary>
    public const string QualityInspection = "QualityInspection";

    /// <summary>Purchase order processing.</summary>
    public const string PurchaseOrderProcessing = "PurchaseOrderProcessing";

    /// <summary>Pallet picking.</summary>
    public const string PalletPicking = "PalletPicking";

    /// <summary>Engineering change.</summary>
    public const string EngineeringChange = "EngineeringChange";

    /// <summary>Any other activity.</summary>
    public const string Custom = "Custom";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [MachineSetup, QualityInspection, PurchaseOrderProcessing, PalletPicking, EngineeringChange, Custom];
}
