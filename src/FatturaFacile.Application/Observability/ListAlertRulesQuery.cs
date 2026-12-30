// <copyright file="ListAlertRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Every alert rule.</summary>
public sealed record ListAlertRulesQuery : IRequest<IReadOnlyList<AlertRuleDto>>;
