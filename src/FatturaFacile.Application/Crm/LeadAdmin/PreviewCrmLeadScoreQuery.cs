// <copyright file="PreviewCrmLeadScoreQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Scores a stored or a hypothetical lead without saving.</summary>
public sealed record PreviewCrmLeadScoreQuery : IQuery<CrmScoreResult>
{
    /// <summary>Gets the stored lead.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the hypothetical lead.</summary>
    public CrmScorePreviewLead? Lead { get; init; }
}
