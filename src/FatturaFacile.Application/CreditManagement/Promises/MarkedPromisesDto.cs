// <copyright file="MarkedPromisesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>The outcome of marking the overdue promises to pay as broken.</summary>
public sealed record MarkedPromisesDto
{
    /// <summary>Gets the number of promises marked as broken.</summary>
    public int Marked { get; init; }
}
