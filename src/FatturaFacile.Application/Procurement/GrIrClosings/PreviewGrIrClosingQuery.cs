// <copyright file="PreviewGrIrClosingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Previews the GR/IR closing of a month: the goods received not invoiced at its end. Nothing is written.
/// </summary>
/// <param name="Period">The month, as "yyyy-MM".</param>
public sealed record PreviewGrIrClosingQuery(string? Period) : IQuery<GrIrClosingPreviewDto>;
