// <copyright file="RecordDowntimeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Adds downtime to an active job card.</summary>
public sealed record RecordDowntimeCommand : ICommand<JobCardDto>, ITransactionalRequest
{
    /// <summary>Gets the job card.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the minutes.</summary>
    public Optional<decimal?> DowntimeMinutes { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
