// <copyright file="CreateCandidateOfferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Writes the job offer letter of a candidate application and, unless told otherwise, sends it.</summary>
public sealed record CreateCandidateOfferCommand : ICommand<JobOfferDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid ApplicationId { get; init; }

    /// <summary>Gets the proposed gross annual salary.</summary>
    public Optional<decimal?> ProposedSalary { get; init; }

    /// <summary>Gets the currency, EUR or CHF; the currency of the opening when left out.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the first day of work.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the employment type; the one of the opening when left out.</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the contract type; permanent when left out.</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the weekly hours; 40 when left out.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the probation months; 3 when left out.</summary>
    public Optional<int?> ProbationMonths { get; init; }

    /// <summary>Gets the last day the offer can be accepted.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>Gets whether to send the offer; true when left out.</summary>
    public Optional<bool?> Send { get; init; }
}
