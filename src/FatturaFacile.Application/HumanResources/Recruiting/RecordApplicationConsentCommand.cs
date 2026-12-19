// <copyright file="RecordApplicationConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Records the consent of a candidate to stay in the pool until a day; it can only keep the application longer.</summary>
public sealed record RecordApplicationConsentCommand : ICommand<JobApplicationDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day the consent lasts until; it must be after today.</summary>
    public Optional<DateOnly?> ConsentUntil { get; init; }
}
