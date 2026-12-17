// <copyright file="GetMrpPeggingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Reads the pegging of a proposal.</summary>
/// <param name="ProposalId">The proposal.</param>
public sealed record GetMrpPeggingQuery(Guid ProposalId) : IQuery<MrpPeggingTreeDto>;
