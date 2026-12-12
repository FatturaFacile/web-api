// <copyright file="DownloadF24QuietanzaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Downloads the receipt attached to a delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record DownloadF24QuietanzaQuery(Guid Id) : IQuery<F24FileDto>;
