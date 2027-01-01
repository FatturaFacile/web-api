// <copyright file="CrmProjectLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The project of a deal.</summary>
public sealed class CrmProjectLinkDto
{
    /// <summary>Gets or sets the opportunity id.</summary>
    public Guid OpportunityId { get; set; }

    /// <summary>Gets or sets the project id.</summary>
    public Guid ProjectId { get; set; }
}
