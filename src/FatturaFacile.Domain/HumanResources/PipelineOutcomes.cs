// <copyright file="PipelineOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The outcomes a stage of the hiring pipeline can close an application with.</summary>
public static class PipelineOutcomes
{
    /// <summary>The candidate was hired.</summary>
    public const string Hired = "hired";

    /// <summary>The candidate was rejected.</summary>
    public const string Rejected = "rejected";
}
