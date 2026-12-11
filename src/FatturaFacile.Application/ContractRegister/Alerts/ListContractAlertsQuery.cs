// <copyright file="ListContractAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Alerts;

/// <summary>
/// Lists the alerts of the contracts of the company, soonest first. The alerts that are still open are listed unless another state
/// is asked for.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The state to keep: open or acknowledged; open when null.</param>
public sealed record ListContractAlertsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<ContractAlertDto>>;
