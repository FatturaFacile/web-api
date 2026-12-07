// <copyright file="RemoveConsolidationMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Removes a company from a consolidation group (Laravel "ConsolidationGroupController@removeMember").
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="MemberId">The member to remove.</param>
public sealed record RemoveConsolidationMemberCommand(Guid GroupId, Guid MemberId) : ICommand<bool>, ITransactionalRequest;
