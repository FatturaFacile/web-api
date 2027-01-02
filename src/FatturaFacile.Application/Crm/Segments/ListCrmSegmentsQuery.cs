// <copyright file="ListCrmSegmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Lists the segments by name.</summary>
public sealed record ListCrmSegmentsQuery : IQuery<IReadOnlyList<CrmSegmentDto>>;
