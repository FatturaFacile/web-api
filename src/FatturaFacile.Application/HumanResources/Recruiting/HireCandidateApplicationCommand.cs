// <copyright file="HireCandidateApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Hires a candidate whose job offer was signed: the employee is created from the offer and the opening counts the hire.</summary>
public sealed record HireCandidateApplicationCommand : ICommand<CandidateHireDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the hire date; the start date of the offer when left out.</summary>
    public Optional<DateOnly?> HireDate { get; init; }

    /// <summary>Gets the work e-mail address; the e-mail address of the candidate when left out.</summary>
    public Optional<string?> WorkEmail { get; init; }

    /// <summary>Gets the manager; the manager of the department when left out.</summary>
    public Optional<Guid?> ManagerId { get; init; }

    /// <summary>Gets whether to start the onboarding checklist; true when left out.</summary>
    public Optional<bool?> StartOnboarding { get; init; }
}
