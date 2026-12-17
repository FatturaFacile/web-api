// <copyright file="ReschedulePlannedOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Moves the dates of an open planned order.</summary>
public sealed record ReschedulePlannedOrderCommand : ICommand<MrpPlannedOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the planned order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the start date.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }
}
