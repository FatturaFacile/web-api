// <copyright file="CloseComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Closes a replied complaint.</summary>
public sealed record CloseComplaintCommand : ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the closure notes.</summary>
    public Optional<string?> ClosureNotes { get; init; }
}
