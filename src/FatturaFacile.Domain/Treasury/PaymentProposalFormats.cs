// <copyright file="PaymentProposalFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The payment file formats a proposal can be made for (Laravel "PaymentProposalService::Formats").
/// </summary>
public static class PaymentProposalFormats
{
    /// <summary>The SEPA credit transfer file (pain.001) of the Italian banks.</summary>
    public const string SepaPain001It = "sepa_pain_001_it";

    /// <summary>The ISO 20022 credit transfer file (pain.001) of the Swiss banks.</summary>
    public const string IsoPain001Ch = "iso_pain_001_ch";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [SepaPain001It, IsoPain001Ch];
}
