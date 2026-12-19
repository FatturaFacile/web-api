// <copyright file="CreateJobApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Records the application of a candidate for an open job posting; it starts in the first stage of the pipeline.</summary>
public sealed record CreateJobApplicationCommand : ICommand<JobApplicationDto>, ITransactionalRequest
{
    /// <summary>Gets the posting applied for.</summary>
    public Optional<Guid?> JobPostingId { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the phone number.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the cover note.</summary>
    public Optional<string?> CoverNote { get; init; }

    /// <summary>Gets where the application came from.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the day until the candidate consents to stay in the pool; it must be after today.</summary>
    public Optional<DateOnly?> ConsentUntil { get; init; }
}
