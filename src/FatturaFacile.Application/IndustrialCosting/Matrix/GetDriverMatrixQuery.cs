// <copyright file="GetDriverMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Gets the cells of a period; the current month by default.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record GetDriverMatrixQuery(int? Year, int? Month) : IQuery<IReadOnlyList<DriverMatrixCellDto>>;
