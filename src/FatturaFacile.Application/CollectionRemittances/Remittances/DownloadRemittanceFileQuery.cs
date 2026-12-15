// <copyright file="DownloadRemittanceFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Downloads a file of a remittance.</summary>
/// <param name="Id">The remittance.</param>
/// <param name="Kind">The kind: main (default), assifact, fatturapa_cession or cession_bordereau.</param>
public sealed record DownloadRemittanceFileQuery(Guid Id, string? Kind) : IQuery<RemittanceFileDto>;
