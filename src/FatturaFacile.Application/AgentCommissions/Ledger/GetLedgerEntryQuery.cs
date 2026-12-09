// <copyright file="GetLedgerEntryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Shows a ledger entry with its movements.
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record GetLedgerEntryQuery(Guid Id) : IRequest<CommissionEntryDto>;
