// <copyright file="MatchResolutionActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The actions that resolve a blocked invoice (Laravel "MatchResolutionAction").
/// </summary>
public static class MatchResolutionActions
{
    /// <summary>
    /// A credit note is requested from the supplier.
    /// </summary>
    public const string RequestCreditNote = "request_credit_note";

    /// <summary>
    /// The invoice is matched again.
    /// </summary>
    public const string Rematch = "rematch";

    /// <summary>
    /// Some discrepant lines are accepted.
    /// </summary>
    public const string PartialResolution = "partial_resolution";

    /// <summary>
    /// A supervisor accepts every discrepancy.
    /// </summary>
    public const string Override = "override";
}
