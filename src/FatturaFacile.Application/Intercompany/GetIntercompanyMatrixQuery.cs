// <copyright file="GetIntercompanyMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the quadrature matrix of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record GetIntercompanyMatrixQuery(Guid GroupId) : IRequest<IntercompanyMatrixDto>
{
    /// <summary>Gets the date; today when absent.</summary>
    public DateOnly? AsOfDate { get; init; }
}
