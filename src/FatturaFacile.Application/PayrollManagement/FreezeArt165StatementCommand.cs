// <copyright file="FreezeArt165StatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Freezes the Art. 165 TUIR statement of the year with the exchange rate it was calculated with; a second call replaces the first.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Options">The year, the exchange rate and the other income.</param>
public sealed record FreezeArt165StatementCommand(Guid EmployeeId, FrontierStatementOptions Options)
    : ICommand<FrontierStatementDto>, ITransactionalRequest, IFrontierStatementRequest;
