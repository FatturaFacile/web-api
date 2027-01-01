// <copyright file="GetCrmSegmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Reads a segment with its member count.</summary>
/// <param name="Id">The segment.</param>
public sealed record GetCrmSegmentQuery(Guid Id) : IQuery<CrmSegmentDto>;
