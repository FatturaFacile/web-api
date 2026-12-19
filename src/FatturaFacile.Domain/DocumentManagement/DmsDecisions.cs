// <copyright file="DmsDecisions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The decisions an approver records on a step.</summary>
public static class DmsDecisions
{
    /// <summary>The step was approved.</summary>
    public const string Approved = "approved";

    /// <summary>The request was rejected at the step.</summary>
    public const string Rejected = "rejected";
}
