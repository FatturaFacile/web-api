// <copyright file="TopUpRetainerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Adds prepaid hours or amount received from the customer to the retainer of a project.</summary>
public sealed record TopUpRetainerCommand : ICommand<RetainerEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the hours topped up.</summary>
    public Optional<decimal?> Hours { get; init; }

    /// <summary>Gets the amount topped up.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the date of the top-up; today when not sent.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
