// <copyright file="DisposeNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Executes the disposition of an NCR.</summary>
public sealed record DisposeNcrCommand : NcrCostFields, ICommand<NcrDto>, ITransactionalRequest
{
    /// <summary>Gets the NCR.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the disposition.</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the notes, required to use the goods as they are.</summary>
    public Optional<string?> DispositionNotes { get; init; }
}
