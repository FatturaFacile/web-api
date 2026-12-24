// <copyright file="CustomsDocumentKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>The documents of a declaration.</summary>
public static class CustomsDocumentKinds
{
    /// <summary>The internal copy of the declaration.</summary>
    public const string Declaration = "declaration";

    /// <summary>The commercial or pro-forma invoice for customs.</summary>
    public const string ProForma = "pro_forma";

    /// <summary>The packing list.</summary>
    public const string PackingList = "packing_list";

    /// <summary>The T1 or T2 transit tracking sheet.</summary>
    public const string TransitSheet = "transit_sheet";
}
