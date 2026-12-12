// <copyright file="PortfolioAllocationKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// What an allocation of an effect settles.
/// </summary>
public static class PortfolioAllocationKinds
{
    /// <summary>The effect covers an installment of a customer invoice.</summary>
    public const string CoversReceivable = "COVERS_RECEIVABLE";

    /// <summary>A payable bill settles a supplier open item.</summary>
    public const string CoversPayable = "COVERS_PAYABLE";

    /// <summary>An endorsed effect offsets a supplier open item.</summary>
    public const string EndorsementOffset = "ENDORSEMENT_OFFSET";
}
