// <copyright file="AddCaseActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Records a call, email, letter, visit, legal action or note done on an open case.</summary>
public sealed record AddCaseActionCommand : ICommand<CaseActionDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of action: call, email, letter, visit, legal or note.</summary>
    public Optional<string?> ActionType { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the day the action was done; today when left out.</summary>
    public Optional<DateOnly?> PerformedOn { get; init; }

    /// <summary>Gets the outcome.</summary>
    public Optional<string?> Outcome { get; init; }
}
