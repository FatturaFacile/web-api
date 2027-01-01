// <copyright file="CrmInteractionPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>A page of the interactions of a contact.</summary>
public sealed class CrmInteractionPage
{
    /// <summary>Gets or sets the data.</summary>
    public IReadOnlyList<CrmActivityDto> Data { get; set; } = [];

    /// <summary>Gets or sets the meta.</summary>
    public CrmInteractionMeta Meta { get; set; } = new();
}
