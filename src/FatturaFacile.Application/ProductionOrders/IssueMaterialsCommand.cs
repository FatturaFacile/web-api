// <copyright file="IssueMaterialsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Issues components to an order.</summary>
public sealed record IssueMaterialsCommand : ICommand<IReadOnlyList<MaterialMovementDto>>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets a value indicating whether more than the open quantity may be issued.</summary>
    public Optional<bool?> AllowOverIssue { get; init; }

    /// <summary>Gets the components.</summary>
    public Optional<IReadOnlyList<MaterialIssueInput>?> Lines { get; init; }
}
