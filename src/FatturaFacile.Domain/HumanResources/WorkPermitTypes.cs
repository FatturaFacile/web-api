// <copyright file="WorkPermitTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Swiss work permit types.</summary>
public static class WorkPermitTypes
{
    /// <summary>Permit G, cross-border worker.</summary>
    public const string CrossBorder = "Permit_G_CrossBorder";

    /// <summary>Permit L, short-term stay.</summary>
    public const string ShortStay = "Permit_L_ShortTerm";

    /// <summary>Permit B, residence.</summary>
    public const string Residence = "Permit_B_Residence";

    /// <summary>Permit C, settlement.</summary>
    public const string Settlement = "Permit_C_Settlement";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [CrossBorder, ShortStay, Residence, Settlement];
}
