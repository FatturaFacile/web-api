// <copyright file="ListIntercompanyReconciliationBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the reconciliation batches of a group, the newest first.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntercompanyReconciliationBatchesQuery(Guid GroupId) : IRequest<IReadOnlyList<IntercompanyReconciliationBatchDto>>;
