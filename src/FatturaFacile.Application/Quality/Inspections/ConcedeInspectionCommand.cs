// <copyright file="ConcedeInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Lets a failed inspection through with a recorded reason.</summary>
public sealed record ConcedeInspectionCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> ConcessionNotes { get; init; }
}
