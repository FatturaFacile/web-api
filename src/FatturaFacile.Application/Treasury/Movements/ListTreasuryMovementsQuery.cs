// <copyright file="ListTreasuryMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Lists the transfers, bank fees and interest the treasury posted, the latest first ("GET /api/v1/treasury/movements").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
/// <param name="MovementType">The type to keep, as sent.</param>
/// <param name="BankAccountId">The bank account to keep (as the paying or the receiving one), as sent.</param>
public sealed record ListTreasuryMovementsQuery(GridRequest Grid, string? MovementType, string? BankAccountId) : IQuery<GridResult<TreasuryMovementDto>>;
