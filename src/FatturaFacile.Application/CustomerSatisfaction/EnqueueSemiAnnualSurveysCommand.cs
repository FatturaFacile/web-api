// <copyright file="EnqueueSemiAnnualSurveysCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Schedules the relationship survey of the active clients of the company, at most one every 180 days each.
/// </summary>
public sealed record EnqueueSemiAnnualSurveysCommand : IRequest<int>;
