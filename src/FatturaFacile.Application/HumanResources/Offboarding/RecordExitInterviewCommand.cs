// <copyright file="RecordExitInterviewCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Records the exit interview of an employee who has left; recording it again replaces the values that are sent.</summary>
public sealed record RecordExitInterviewCommand : ICommand<ExitInterviewDto>, ITransactionalRequest
{
    /// <summary>Gets the employee who left.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the employee who held the interview.</summary>
    public Optional<Guid?> InterviewerEmployeeId { get; init; }

    /// <summary>Gets the day the interview was held.</summary>
    public Optional<DateOnly?> ConductedOn { get; init; }

    /// <summary>Gets the reason for leaving.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets whether the employee would recommend the company.</summary>
    public Optional<bool?> WouldRecommend { get; init; }

    /// <summary>Gets whether the employee may be hired again.</summary>
    public Optional<bool?> EligibleForRehire { get; init; }

    /// <summary>Gets the satisfaction rating, from 1 to 5.</summary>
    public Optional<int?> SatisfactionRating { get; init; }

    /// <summary>Gets the feedback.</summary>
    public Optional<string?> Feedback { get; init; }
}
