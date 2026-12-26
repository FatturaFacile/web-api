// <copyright file="AuditBulkDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Scans the stored records of an entity.</summary>
/// <param name="Entity">The entity key.</param>
public sealed record AuditBulkDataQuery(string? Entity) : IRequest<BulkAuditDto>;
