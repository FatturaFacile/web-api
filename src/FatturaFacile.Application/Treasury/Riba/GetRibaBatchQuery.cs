// <copyright file="GetRibaBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Shows a Ri.Ba. batch with its receipts and their status.
/// </summary>
/// <param name="BatchId">The payment batch.</param>
public sealed record GetRibaBatchQuery(Guid BatchId) : IQuery<RibaPresentationDto>;
