// <copyright file="GetRibaFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Downloads the frozen CBI flat file of an exported Ri.Ba. batch.
/// </summary>
/// <param name="BatchId">The payment batch.</param>
public sealed record GetRibaFileQuery(Guid BatchId) : IQuery<RibaFileDto>;
