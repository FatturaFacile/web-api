// <copyright file="ApplySmartProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Books a proposal on behalf of the authenticated user.</summary>
/// <param name="ProposalId">The proposal.</param>
public sealed record ApplySmartProposalCommand(Guid ProposalId) : ICommand<SmartLineDto>, ITransactionalRequest;
