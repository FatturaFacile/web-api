// <copyright file="InvestigateComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Starts the investigation of a received complaint.</summary>
public sealed record InvestigateComplaintCommand : ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner of the investigation.</summary>
    public Optional<Guid?> OwnerId { get; init; }
}
