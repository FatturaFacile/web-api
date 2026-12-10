// <copyright file="ContractRoundDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A negotiation round as the API returns it (Laravel "NegotiationRoundResource").
/// </summary>
/// <param name="Id">The round.</param>
/// <param name="ContractKind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="RoundNo">The number of the round.</param>
/// <param name="Status">The state: open or closed.</param>
/// <param name="Outcome">How the round ended.</param>
/// <param name="Summary">The summary.</param>
/// <param name="OpenedBy">The user who opened the round.</param>
/// <param name="ClosedAt">When the round was closed.</param>
/// <param name="CreatedAt">When the round was opened.</param>
public sealed record ContractRoundDto(
    Guid Id,
    string ContractKind,
    Guid ContractId,
    int RoundNo,
    string Status,
    string? Outcome,
    string? Summary,
    Guid? OpenedBy,
    DateTime? ClosedAt,
    DateTime? CreatedAt);
