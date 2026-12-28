// <copyright file="DonationReceiptHolder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>What a donation receipt says about the donor and the gift, frozen at issue.</summary>
/// <param name="Name">The donor.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="Address">The address.</param>
/// <param name="Kind">money or in_kind.</param>
/// <param name="InKindDescription">What was given in kind.</param>
/// <param name="ReceivedOn">When the gift was received.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="Campaign">The campaign.</param>
public sealed record DonationReceiptHolder(
    string Name,
    string? TaxCode,
    string? Address,
    string Kind,
    string? InKindDescription,
    DateOnly ReceivedOn,
    string? PaymentMethod,
    string? Campaign);
