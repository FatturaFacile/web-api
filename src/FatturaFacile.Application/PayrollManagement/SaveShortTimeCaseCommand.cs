// <copyright file="SaveShortTimeCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Opens a short-time work case.</summary>
public sealed record SaveShortTimeCaseCommand : ICommand<PayrollShortTimeCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the department concerned, none for the whole company.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the cause of the loss of work.</summary>
    public Optional<string?> Cause { get; init; }

    /// <summary>Gets the day the authorities were notified.</summary>
    public Optional<DateOnly?> NotifiedOn { get; init; }

    /// <summary>Gets a value indicating whether the case is urgent.</summary>
    public Optional<bool?> IsUrgent { get; init; }

    /// <summary>Gets the first day of the short-time work.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day of the short-time work.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the reference the authorities gave to the case.</summary>
    public Optional<string?> AuthorityReference { get; init; }
}
