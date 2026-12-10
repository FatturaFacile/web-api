// <copyright file="IssueCpqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Issuing;

/// <summary>
/// Freezes and sends a revision ("POST /api/v1/cpq/quotes/{id}/issue"); with <see cref="OverrideMarginGuardrail"/> a manager
/// sends it although its margin is below the minimum ("POST /api/v1/cpq/quotes/{id}/approve-and-issue").
/// </summary>
/// <param name="Id">The revision.</param>
/// <param name="OverrideMarginGuardrail">Whether a manager overrides the margin guardrail of the quote.</param>
public sealed record IssueCpqQuoteCommand(Guid Id, bool OverrideMarginGuardrail = false) : ICommand<CpqIssueResultDto>, ITransactionalRequest
{
    /// <summary>Gets the days the proposal stays valid, from 1 to 365; the default of the module when not sent.</summary>
    public Optional<int?> ValidityDays { get; init; }

    /// <summary>Gets a value indicating whether the customer link is protected by a PIN.</summary>
    public Optional<bool?> UsePin { get; init; }
}
