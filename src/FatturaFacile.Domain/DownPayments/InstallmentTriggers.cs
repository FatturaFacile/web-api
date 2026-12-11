// <copyright file="InstallmentTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The event that makes an installment of the payment plan due.
/// </summary>
public static class InstallmentTriggers
{
    /// <summary>When the order is confirmed.</summary>
    public const string OnOrderConfirmation = "on_order_confirmation";

    /// <summary>When the material is delivered.</summary>
    public const string OnMaterialDelivery = "on_material_delivery";

    /// <summary>At a progress milestone.</summary>
    public const string OnMilestoneSal = "on_milestone_sal";

    /// <summary>At commissioning.</summary>
    public const string OnCommissioning = "on_commissioning";

    /// <summary>At a given date.</summary>
    public const string CustomDate = "custom_date";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [OnOrderConfirmation, OnMaterialDelivery, OnMilestoneSal, OnCommissioning, CustomDate];
}
