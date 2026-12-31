// <copyright file="WorkflowSubjectFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>What the server knows about a document under approval.</summary>
/// <param name="Label">The number or title shown to approvers.</param>
/// <param name="Amount">The amount of the document, when it has one.</param>
/// <param name="Currency">The currency of the amount.</param>
public sealed record WorkflowSubjectFacts(string Label, decimal? Amount = null, string? Currency = null);
