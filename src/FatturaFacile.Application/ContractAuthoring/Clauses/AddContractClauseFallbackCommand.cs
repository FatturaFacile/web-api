// <copyright file="AddContractClauseFallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Adds a ranked fallback wording to a clause; rank 1 is tried first and the next free rank is used when none is sent.
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The text.</param>
/// <param name="Rank">The rank (1 to 50), or null for the next free one.</param>
/// <param name="RequiresApproval">Whether using the fallback needs an approval (false when not sent).</param>
public sealed record AddContractClauseFallbackCommand(Guid Id, string? Title, string? Body, int? Rank, bool? RequiresApproval)
    : ICommand<ContractClauseDto>, ITransactionalRequest;
