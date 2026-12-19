// <copyright file="ApplyToJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Applies to a published job from the careers page, with the CV and the consent to the processing of the data.</summary>
public sealed record ApplyToJobCommand : ICommand<ApplicationReceivedDto>, ITransactionalRequest
{
    /// <summary>Gets the careers slug.</summary>
    public string? Slug { get; init; }

    /// <summary>Gets the job opening.</summary>
    public Guid JobId { get; init; }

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

    /// <summary>Gets a value indicating whether the candidate accepted the processing of the data.</summary>
    public Optional<bool?> ConsentAccepted { get; init; }

    /// <summary>Gets the version of the consent text the candidate accepted.</summary>
    public Optional<string?> ConsentTextVersion { get; init; }

    /// <summary>Gets the honeypot field, which a person leaves empty.</summary>
    public Optional<string?> Website { get; init; }

    /// <summary>Gets the CV, read from the upload.</summary>
    public EmployeeDocumentUpload? Cv { get; init; }
}
