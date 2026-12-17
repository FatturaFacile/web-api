// <copyright file="UpdateCapaActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Changes the sent fields of an open or running action.</summary>
public sealed record UpdateCapaActionCommand : CapaFields, ICommand<CapaActionDto>, ITransactionalRequest
{
    /// <summary>Gets the action.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the implementation notes.</summary>
    public Optional<string?> ImplementationNotes { get; init; }
}
