// <copyright file="RunSmartReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Computes the proposals of the open lines of a statement, optionally booking the confident, unambiguous ones.</summary>
public sealed record RunSmartReconciliationCommand : ICommand<SmartRunDto>, ITransactionalRequest
{
    /// <summary>Gets the statement.</summary>
    public Guid? StatementId { get; init; }

    /// <summary>Gets a value indicating whether the unambiguous proposals are booked.</summary>
    public bool? AutoApply { get; init; }
}
