// <copyright file="AcknowledgeKpiAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Marks a breach as handled.</summary>
/// <param name="Id">The alert.</param>
public sealed record AcknowledgeKpiAlertCommand(Guid Id) : IRequest<KpiAcknowledgementDto>;
