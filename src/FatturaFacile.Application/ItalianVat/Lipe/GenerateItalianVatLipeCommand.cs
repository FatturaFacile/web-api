// <copyright file="GenerateItalianVatLipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Builds, or rebuilds, the LIPE communication of a quarter.
/// </summary>
public sealed record GenerateItalianVatLipeCommand : ICommand<ItalianVatLipeDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the quarter.</summary>
    public int? Quarter { get; init; }
}
