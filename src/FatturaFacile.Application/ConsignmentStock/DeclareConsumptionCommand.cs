// <copyright file="DeclareConsumptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Declares a consumption and generates the invoice or purchase order.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Mode">"direct" or "shelf_difference".</param>
/// <param name="PeriodDate">The period date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record DeclareConsumptionCommand(
    Guid AgreementId,
    string? Mode,
    DateOnly? PeriodDate,
    string? Notes,
    IReadOnlyList<ConsumptionLineInput> Lines)
    : ICommand<ConsignmentConsumptionResultDto>, ITransactionalRequest;
