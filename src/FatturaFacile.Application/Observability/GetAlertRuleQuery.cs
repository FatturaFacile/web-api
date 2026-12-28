// <copyright file="GetAlertRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>One alert rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record GetAlertRuleQuery(Guid Id) : IRequest<AlertRuleDto>;
