// <copyright file="SavePermitProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Creates or updates the permit profile of an employee.</summary>
public sealed record SavePermitProfileCommand : ICommand<PermitProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the permit type.</summary>
    public Optional<string?> PermitType { get; init; }

    /// <summary>Gets the permit number.</summary>
    public Optional<string?> PermitNumber { get; init; }

    /// <summary>Gets the issuing canton.</summary>
    public Optional<string?> IssuingCanton { get; init; }

    /// <summary>Gets the issue date.</summary>
    public Optional<DateOnly?> IssueDate { get; init; }

    /// <summary>Gets the permit expiry date.</summary>
    public Optional<DateOnly?> PermitExpiryDate { get; init; }

    /// <summary>Gets the renewal submitted at.</summary>
    public Optional<DateOnly?> RenewalSubmittedAt { get; init; }

    /// <summary>Gets the cross border regime.</summary>
    public Optional<string?> CrossBorderRegime { get; init; }

    /// <summary>Gets the first cross border employment date.</summary>
    public Optional<DateOnly?> FirstCrossBorderEmploymentDate { get; init; }

    /// <summary>Gets the weekly return confirmed.</summary>
    public Optional<bool?> WeeklyReturnConfirmed { get; init; }

    /// <summary>Gets the weekly return last verified at.</summary>
    public Optional<DateOnly?> WeeklyReturnLastVerifiedAt { get; init; }

    /// <summary>Gets the remote work days cap percent.</summary>
    public Optional<decimal?> RemoteWorkDaysCapPercent { get; init; }

    /// <summary>Gets the annual working days baseline.</summary>
    public Optional<int?> AnnualWorkingDaysBaseline { get; init; }

    /// <summary>Gets the remote work days used ytd.</summary>
    public Optional<decimal?> RemoteWorkDaysUsedYtd { get; init; }
}
