// <copyright file="ActOnMrpProposalsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Firms, releases or dismisses proposals.</summary>
/// <param name="ProposalIds">The proposals.</param>
/// <param name="Action">firm, release or dismiss.</param>
public sealed record ActOnMrpProposalsCommand(IReadOnlyList<string>? ProposalIds, string? Action) : ICommand<MrpActionResultDto>, ITransactionalRequest;
