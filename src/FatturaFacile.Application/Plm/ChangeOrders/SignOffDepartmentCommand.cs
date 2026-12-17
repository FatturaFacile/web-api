// <copyright file="SignOffDepartmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Records the sign-off of a department.</summary>
public sealed record SignOffDepartmentCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<string?> Department { get; init; }

    /// <summary>Gets the decision: approve or reject.</summary>
    public Optional<string?> Decision { get; init; }

    /// <summary>Gets the comment, required to reject.</summary>
    public Optional<string?> Comment { get; init; }

    /// <summary>Gets the declared role.</summary>
    public Optional<string?> ActorRole { get; init; }
}
