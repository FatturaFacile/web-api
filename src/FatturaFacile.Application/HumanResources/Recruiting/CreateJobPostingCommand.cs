// <copyright file="CreateJobPostingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Creates a job posting, a draft unless it is opened at once.</summary>
public sealed record CreateJobPostingCommand : ICommand<JobPostingDto>, ITransactionalRequest
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the position the vacancy fills.</summary>
    public Optional<Guid?> PositionId { get; init; }

    /// <summary>Gets the place of work.</summary>
    public Optional<string?> Location { get; init; }

    /// <summary>Gets the employment type (full_time when left out).</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the status: draft (the default) or open.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the day the posting opens.</summary>
    public Optional<DateOnly?> OpensOn { get; init; }

    /// <summary>Gets the day the posting closes.</summary>
    public Optional<DateOnly?> ClosesOn { get; init; }
}
