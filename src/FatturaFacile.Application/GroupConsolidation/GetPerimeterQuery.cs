// <copyright file="GetPerimeterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads one perimeter.</summary>
/// <param name="Id">The perimeter.</param>
public sealed record GetPerimeterQuery(Guid Id)
    : IQuery<PerimeterDto>;
