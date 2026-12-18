// <copyright file="RevenuePosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>The contract asset and cost of revenue movements of a recognition run or of the closure of a project.</summary>
/// <param name="Source">The source type.</param>
/// <param name="SourceId">The document.</param>
/// <param name="Date">The posting date.</param>
/// <param name="Description">The description.</param>
/// <param name="Prefix">The prefix of the entry number.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="AssetChange">The signed change of the contract asset against revenue.</param>
/// <param name="CostRelease">The signed cost of revenue released from work in progress.</param>
public sealed record RevenuePosting(string Source, Guid SourceId, DateOnly Date, string Description, string Prefix, Guid ProjectId, decimal AssetChange, decimal CostRelease);
