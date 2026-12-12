// <copyright file="DownloadF24FileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Gets the generated telematic file.</summary>
/// <param name="Id">The delegation.</param>
public sealed record DownloadF24FileQuery(Guid Id) : IQuery<F24FileDto>;
