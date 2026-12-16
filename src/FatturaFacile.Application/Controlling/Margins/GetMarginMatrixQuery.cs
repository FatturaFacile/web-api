// <copyright file="GetMarginMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Crosses two dimensions of the margins.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetMarginMatrixQuery(MarginFilter Filter) : IQuery<MarginMatrixDto>;
