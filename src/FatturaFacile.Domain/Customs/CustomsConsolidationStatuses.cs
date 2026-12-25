// <copyright file="CustomsConsolidationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of a consolidation.</summary>
public static class CustomsConsolidationStatuses
{
    /// <summary>Dossiers can be added.</summary>
    public const string Open = "open";

    /// <summary>The freight was shared out.</summary>
    public const string Allocated = "allocated";
}
