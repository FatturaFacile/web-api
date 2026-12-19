// <copyright file="DmsListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The grid columns of the document manager listings.</summary>
public static class DmsListing
{
    /// <summary>Gets the columns of the approval requests.</summary>
    public static GridColumnMap<DmsApprovalRequest> ApprovalRequests { get; } = new GridColumnMap<DmsApprovalRequest>()
        .Add("id", x => x.Id)
        .Add("document_id", x => x.DocumentId)
        .Add("template_id", x => x.TemplateId)
        .Add("template_name", x => x.TemplateName)
        .Add("status", x => x.Status)
        .Add("requested_by", x => x.RequestedBy)
        .Add("created_at", x => x.CreatedAt);
}
