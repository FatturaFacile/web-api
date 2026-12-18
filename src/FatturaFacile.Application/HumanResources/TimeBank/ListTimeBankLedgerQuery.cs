// <copyright file="ListTimeBankLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Lists the lines of a time bank ledger, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The user; the own one when it is null.</param>
/// <param name="From">The first effective day.</param>
/// <param name="To">The last effective day.</param>
public sealed record ListTimeBankLedgerQuery(GridRequest Grid, Guid? EmployeeId, DateOnly? From, DateOnly? To) : IRequest<GridResult<TimeBankEntryDto>>;
