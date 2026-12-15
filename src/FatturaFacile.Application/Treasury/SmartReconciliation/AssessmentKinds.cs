// <copyright file="AssessmentKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>How a movement settles a document.</summary>
public static class AssessmentKinds
{
    /// <summary>Within the tolerance.</summary>
    public const string Exact = "exact";

    /// <summary>A shortfall the bank kept as commission.</summary>
    public const string FeeTolerance = "fee_tolerance";

    /// <summary>A part of the balance.</summary>
    public const string Partial = "partial";

    /// <summary>A document in another currency, with an exchange difference.</summary>
    public const string Fx = "fx";
}
