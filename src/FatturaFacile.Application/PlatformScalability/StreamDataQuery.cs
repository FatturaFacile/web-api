// <copyright file="StreamDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Streams a whole dataset.</summary>
/// <param name="Resource">The dataset.</param>
/// <param name="Filter">The filters.</param>
/// <param name="Format">The format.</param>
public sealed record StreamDataQuery(string Resource, DataFilter Filter, string? Format) : IRequest<DataStreamDto>;
