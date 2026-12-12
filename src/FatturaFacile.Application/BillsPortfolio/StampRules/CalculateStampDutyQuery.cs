// <copyright file="CalculateStampDutyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Computes the statutory stamp duty and checks the declared one; nothing is stored.</summary>
public sealed record CalculateStampDutyQuery : IQuery<StampAssessment>
{
    /// <summary>Gets the kind of instrument.</summary>
    public Optional<string?> EffectType { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the declared duty.</summary>
    public Optional<decimal?> StampDutyDeclared { get; init; }

    /// <summary>Gets the issue date (today by default).</summary>
    public Optional<DateOnly?> IssueDate { get; init; }

    /// <summary>Gets the country (the company one by default).</summary>
    public Optional<string?> Country { get; init; }
}
