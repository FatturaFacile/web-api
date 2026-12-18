// <copyright file="GetTimerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Shows the running timer of the caller.</summary>
public sealed record GetTimerQuery : IQuery<TimerDto?>;
