// <copyright file="IRebateSettlementStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// A step of the approval workflow of a settlement proposal: submit, approve, execute or cancel.
/// </summary>
public interface IRebateSettlementStep
{
    /// <summary>Gets the proposal.</summary>
    public Guid SettlementId { get; }

    /// <summary>Gets the version of the proposal the caller read; when sent, it must still be the current one.</summary>
    public Optional<int?> Version { get; }
}
