// <copyright file="PreloadUsSalesTaxCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Preloads the state level sales tax rates of the reference catalog (Laravel "UsTaxController@preload").
/// </summary>
public sealed record PreloadUsSalesTaxCommand : ICommand<UsTaxPreloadDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the state codes to preload; <see langword="null"/> preloads every state of the catalog.
    /// </summary>
    public IReadOnlyList<string>? States { get; init; }
}
