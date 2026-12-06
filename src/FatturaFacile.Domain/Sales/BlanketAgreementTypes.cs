// <copyright file="BlanketAgreementTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The ways a blanket agreement is consumed ("blanket_agreements.agreement_type").
/// </summary>
public static class BlanketAgreementTypes
{
    /// <summary>
    /// Each line commits a quantity; a call-off consumes the quantity of its lines.
    /// </summary>
    public const string QuantityBased = "quantity_based";

    /// <summary>
    /// The agreement commits an amount; a call-off consumes the amount, net of discount.
    /// </summary>
    public const string ValueBased = "value_based";

    /// <summary>
    /// Gets every type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [QuantityBased, ValueBased];
}
