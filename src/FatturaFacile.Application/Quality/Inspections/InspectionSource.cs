// <copyright file="InspectionSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>The document that asks for inspections.</summary>
/// <param name="Type">The source type.</param>
/// <param name="Id">The source identifier.</param>
/// <param name="Reference">The source number.</param>
/// <param name="SupplierId">The supplier, for a receipt.</param>
public sealed record InspectionSource(string Type, Guid Id, string? Reference, Guid? SupplierId = null);
