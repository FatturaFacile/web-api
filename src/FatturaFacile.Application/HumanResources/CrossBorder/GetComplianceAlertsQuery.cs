// <copyright file="GetComplianceAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Reads the compliance alerts.</summary>
public sealed record GetComplianceAlertsQuery : IRequest<ComplianceAlertsDto>;
