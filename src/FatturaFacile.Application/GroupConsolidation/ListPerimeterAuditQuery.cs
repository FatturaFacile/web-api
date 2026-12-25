// <copyright file="ListPerimeterAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the audit trail of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ListPerimeterAuditQuery(Guid PerimeterId)
    : IQuery<IReadOnlyList<PerimeterAuditDto>>;
