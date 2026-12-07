// <copyright file="UsTaxPreloadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The outcome of the preload of the state rates (Laravel "UsTaxController@preload").
/// </summary>
/// <param name="Created">The states whose jurisdiction and rate were created.</param>
/// <param name="Skipped">The states that already had a state jurisdiction.</param>
public sealed record UsTaxPreloadDto(IReadOnlyList<string> Created, IReadOnlyList<string> Skipped);
