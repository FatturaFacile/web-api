// <copyright file="ChainPlanSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The source and the installment plan of a chain, shared by the plan preview and the creation of a chain (Laravel "PlanRules").
/// </summary>
public sealed record ChainPlanSpec
{
    /// <summary>The most installments of a plan.</summary>
    public const int MaxInstallments = 24;

    /// <summary>Gets the kind of source: sales_order, quote or contract (required).</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the source document (required).</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the preset template, used when no installments are given.</summary>
    public Optional<string?> Template { get; init; }

    /// <summary>Gets the installments (at most 24).</summary>
    public Optional<IReadOnlyList<InstallmentSpec>?> Installments { get; init; }

    /// <summary>Gets the contract, for a contract source.</summary>
    public Optional<ContractSpec?> Contract { get; init; }
}
