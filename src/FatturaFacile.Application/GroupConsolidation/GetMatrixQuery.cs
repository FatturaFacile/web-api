// <copyright file="GetMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the consolidation worksheet.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetMatrixQuery(Guid PerimeterId) : IQuery<MatrixDto>;
