// <copyright file="CandidateApplicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A candidate application with its history, consent, CV and current offer.</summary>
public sealed record CandidateApplicationDto : CandidateCardDto
{
    /// <summary>Initializes a new instance of the <see cref="CandidateApplicationDto"/> class from its card.</summary>
    /// <param name="card">The card.</param>
    public CandidateApplicationDto(CandidateCardDto card)
        : base(card)
    {
    }

    /// <summary>Gets the cover letter.</summary>
    public string? CoverLetter { get; init; }

    /// <summary>Gets the internal notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the language of the candidate.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the stored CV, or null.</summary>
    public CandidateCvDto? Cv { get; init; }

    /// <summary>Gets the privacy consent.</summary>
    public CandidateConsentDto Consent { get; init; } = new();

    /// <summary>Gets the rejection, or null.</summary>
    public CandidateRejectionDto? Rejection { get; init; }

    /// <summary>Gets the stages the application went through, oldest first.</summary>
    public IReadOnlyList<CandidateHistoryDto> History { get; init; } = [];

    /// <summary>Gets the current job offer, or null.</summary>
    public JobOfferDto? Offer { get; init; }

    /// <summary>Gets the employee the candidate became, or null.</summary>
    public Guid? HiredEmployeeId { get; init; }
}
