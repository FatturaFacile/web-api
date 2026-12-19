// <copyright file="GetArt165StatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the annual Art. 165 TUIR statement of a new frontier worker from the closed runs: income, franchigia, IRPEF, Swiss tax paid and the foreign tax credit.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Options">The year, the exchange rate and the other income.</param>
public sealed record GetArt165StatementQuery(Guid EmployeeId, FrontierStatementOptions Options) : IQuery<FrontierStatementDto>, IFrontierStatementRequest;
