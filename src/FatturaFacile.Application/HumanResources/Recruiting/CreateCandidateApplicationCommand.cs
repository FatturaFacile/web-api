// <copyright file="CreateCandidateApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Enters a candidate application by hand on behalf of a candidate, with an optional CV.</summary>
public sealed record CreateCandidateApplicationCommand : ICommand<CandidateApplicationDto>, ITransactionalRequest
{
    /// <summary>Gets the job opening.</summary>
    public Optional<Guid?> JobOpeningId { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the phone number.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the cover letter.</summary>
    public Optional<string?> CoverLetter { get; init; }

    /// <summary>Gets the language of the candidate.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets where the application came from.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the months the application is kept.</summary>
    public Optional<int?> RetentionMonths { get; init; }

    /// <summary>Gets the CV, or null.</summary>
    public EmployeeDocumentUpload? Cv { get; init; }
}
