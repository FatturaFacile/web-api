// <copyright file="ContractVersionDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>The text and the origin of a contract document version that is about to be added.</summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="Body">The text.</param>
/// <param name="Source">Where the text comes from.</param>
/// <param name="Notes">The notes, or null.</param>
/// <param name="TemplateId">The template the text was assembled from, or null.</param>
/// <param name="Variables">The values given to the template as JSON, or null.</param>
public sealed record ContractVersionDraft(string Kind, Guid ContractId, string Body, string Source, string? Notes = null, Guid? TemplateId = null, string? Variables = null);
