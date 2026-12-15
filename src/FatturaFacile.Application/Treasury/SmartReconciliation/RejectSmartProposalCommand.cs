// <copyright file="RejectSmartProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Discards a proposal.</summary>
/// <param name="ProposalId">The proposal.</param>
public sealed record RejectSmartProposalCommand(Guid ProposalId) : ICommand<SmartProposalDto>, ITransactionalRequest;
