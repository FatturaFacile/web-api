// <copyright file="CrmInteractionMeta.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>The paging of the interactions of a contact.</summary>
public sealed class CrmInteractionMeta
{
    /// <summary>Gets or sets the current page.</summary>
    public int CurrentPage { get; set; }

    /// <summary>Gets or sets the last page.</summary>
    public int LastPage { get; set; }

    /// <summary>Gets or sets the total.</summary>
    public int Total { get; set; }

    /// <summary>Gets or sets the server time.</summary>
    public DateTime ServerTime { get; set; }
}
