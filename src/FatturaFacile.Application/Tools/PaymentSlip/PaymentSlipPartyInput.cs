// <copyright file="PaymentSlipPartyInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>A creditor or a payer of a payment slip.</summary>
public sealed class PaymentSlipPartyInput
{
    /// <summary>Gets the name of the person or company.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the street.</summary>
    public string? Street { get; init; }

    /// <summary>Gets the building number.</summary>
    public string? HouseNumber { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the town.</summary>
    public string? Town { get; init; }

    /// <summary>Gets the two-letter country code; "CH" when omitted.</summary>
    public string? Country { get; init; }
}
