// <copyright file="TransitionRegisterContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Moves a contract along its lifecycle; every change is kept in the history. Terminating is final, needs a reason and is reserved to
/// owners, administrators, accountants and the manager of that kind of contract.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record TransitionRegisterContractCommand(string Kind, Guid ContractId) : ICommand<RegisterContractDto>, ITransactionalRequest
{
    /// <summary>Gets the status to move to: draft, review, active, renewal, expired or terminated.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets why (1000 characters at most); required to terminate.</summary>
    public Optional<string?> Reason { get; init; }
}
