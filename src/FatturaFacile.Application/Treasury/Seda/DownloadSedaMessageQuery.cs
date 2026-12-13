// <copyright file="DownloadSedaMessageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Downloads the XML of a message.</summary>
/// <param name="Id">The message.</param>
public sealed record DownloadSedaMessageQuery(Guid Id) : IQuery<SedaFileDto>;
