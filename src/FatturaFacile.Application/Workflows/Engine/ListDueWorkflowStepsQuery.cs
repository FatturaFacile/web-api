// <copyright file="ListDueWorkflowStepsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>The pending steps the clock has to look at: past their time limit, or with a reminder or escalation to do.</summary>
public sealed record ListDueWorkflowStepsQuery : IQuery<IReadOnlyList<Guid>>;
