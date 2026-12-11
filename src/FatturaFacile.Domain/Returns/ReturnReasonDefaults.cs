// <copyright file="ReturnReasonDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The reason codes every company starts with (Laravel "ReturnReasonCode::Defaults").
/// </summary>
public static class ReturnReasonDefaults
{
    /// <summary>Gets the default reason codes: code, English label and whether the reason is a defect.</summary>
    public static IReadOnlyList<(string Code, string Label, bool IsDefect)> All { get; } =
    [
        ("defective", "Defective or not working", true),
        ("damaged_in_transit", "Damaged in transit", true),
        ("wrong_item", "Wrong item delivered", false),
        ("not_as_described", "Not as described", false),
        ("changed_mind", "Changed mind", false),
        ("other", "Other", false),
        ("right_of_withdrawal", "Right of withdrawal / Commercial return", false),
        ("commercial_return", "Commercial return / Agreement", false),
        ("wrong_shipment", "Wrong shipment", false),
        ("doa", "Dead On Arrival (DOA)", true),
        ("warranty_defect", "Warranty defect", true),
    ];
}
