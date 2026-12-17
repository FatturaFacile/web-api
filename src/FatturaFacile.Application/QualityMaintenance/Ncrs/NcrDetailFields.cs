// <copyright file="NcrDetailFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>The detail fields of a non-conformity.</summary>
public abstract record NcrDetailFields
{
    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> QuantityAffected { get; init; }

    /// <summary>Gets the defective quantity.</summary>
    public Optional<decimal?> QuantityDefective { get; init; }

    /// <summary>Gets the defect code.</summary>
    public Optional<string?> DefectCode { get; init; }

    /// <summary>Gets what is done with the affected goods.</summary>
    public Optional<string?> ContainmentDisposition { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public Optional<decimal?> ActualCost { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }
}
