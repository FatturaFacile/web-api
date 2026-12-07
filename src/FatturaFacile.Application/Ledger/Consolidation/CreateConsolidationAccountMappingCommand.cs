// <copyright file="CreateConsolidationAccountMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Maps an account of a member to an account of the group chart (Laravel "ConsolidationInputController@storeAccountMapping").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateConsolidationAccountMappingCommand(Guid GroupId) : ICommand<ConsolidationAccountMappingDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the tenant of the member (a member of the group).
    /// </summary>
    public Guid? MemberTenantId { get; init; }

    /// <summary>
    /// Gets the account of the member.
    /// </summary>
    public Guid? AccountId { get; init; }

    /// <summary>
    /// Gets the code of the group account (at most 40 characters).
    /// </summary>
    public string? GroupAccountCode { get; init; }

    /// <summary>
    /// Gets the name of the group account (at most 255 characters).
    /// </summary>
    public string? GroupAccountName { get; init; }
}
