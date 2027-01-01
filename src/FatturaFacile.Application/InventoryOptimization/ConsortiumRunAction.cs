// <copyright file="ConsortiumRunAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium run action.</summary>
public enum ConsortiumRunAction
{
    /// <summary>Approve a draft run.</summary>
    Approve = 0,

    /// <summary>Create the requisition of an approved run.</summary>
    Order = 1,

    /// <summary>Cancel a draft or approved run.</summary>
    Cancel = 2,
}
