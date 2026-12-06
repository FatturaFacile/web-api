// <copyright file="ProcurementPeriodInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// The period of a procurement report as the client sent it (Laravel "ProcurementPeriodRequest"): the first and the last day
/// ("yyyy-MM-dd"), the comments and the reporting dimension.
/// </summary>
public sealed record ProcurementPeriodInput
{
    /// <summary>
    /// The reporting dimensions the request accepts.
    /// </summary>
    public static readonly IReadOnlyList<string> Dimensions = ["supplier", "category", "cost_center"];

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public Optional<string?> From { get; init; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public Optional<string?> To { get; init; }

    /// <summary>
    /// Gets the comments of the evaluator.
    /// </summary>
    public Optional<string?> Comments { get; init; }

    /// <summary>
    /// Gets the reporting dimension ("supplier", "category" or "cost_center").
    /// </summary>
    public Optional<string?> Dimension { get; init; }
}
