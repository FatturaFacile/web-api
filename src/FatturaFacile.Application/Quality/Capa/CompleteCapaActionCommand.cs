// <copyright file="CompleteCapaActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Records that an action was carried out.</summary>
public sealed record CompleteCapaActionCommand : ICommand<CapaActionDto>, ITransactionalRequest
{
    /// <summary>Gets the action.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the effectiveness check.</summary>
    public Optional<DateOnly?> EffectivenessCheckDueDate { get; init; }

    /// <summary>Gets the implementation notes.</summary>
    public Optional<string?> ImplementationNotes { get; init; }
}
