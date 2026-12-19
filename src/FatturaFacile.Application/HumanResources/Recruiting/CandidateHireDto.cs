// <copyright file="CandidateHireDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The result of hiring a candidate.</summary>
public sealed record CandidateHireDto
{
    /// <summary>Gets the application, now hired.</summary>
    public CandidateApplicationDto Application { get; init; } = null!;

    /// <summary>Gets the new employee.</summary>
    public CandidateHiredEmployeeDto Employee { get; init; } = null!;

    /// <summary>Gets the job opening with its new hire count.</summary>
    public JobOpeningDto JobOpening { get; init; } = null!;

    /// <summary>Gets the onboarding that was started, if any.</summary>
    public CandidateOnboardingDto Onboarding { get; init; } = null!;
}
