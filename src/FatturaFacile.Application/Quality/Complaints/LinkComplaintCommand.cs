// <copyright file="LinkComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Links an existing non-conformity and/or action to a complaint.</summary>
public sealed record LinkComplaintCommand : ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Optional<Guid?> NonconformityId { get; init; }

    /// <summary>Gets the corrective or preventive action.</summary>
    public Optional<Guid?> CapaActionId { get; init; }
}
