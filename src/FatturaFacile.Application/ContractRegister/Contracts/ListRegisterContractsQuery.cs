// <copyright file="ListRegisterContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Lists the contracts of the register, soonest end date first. Customer contracts are not part of the list yet.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Kind">The kind to keep: customer (an empty list) or supplier; both when null.</param>
/// <param name="Status">The status to keep, as stored.</param>
/// <param name="ExpiringWithinDays">Keeps the contracts that end within this many days from today; everything when null or 0.</param>
/// <param name="Search">A text found in the number or in the title.</param>
public sealed record ListRegisterContractsQuery(GridRequest Grid, string? Kind, string? Status, int? ExpiringWithinDays, string? Search)
    : IQuery<GridResult<RegisterContractDto>>;
