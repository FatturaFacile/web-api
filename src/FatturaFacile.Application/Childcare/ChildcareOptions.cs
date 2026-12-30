// <copyright file="ChildcareOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The options of the childcare module (section "Childcare").</summary>
public sealed class ChildcareOptions
{
    /// <summary>Gets or sets the address of the family portal; the personal token is appended.</summary>
    public string FamilyPortalUrl { get; set; } = "https://localhost:4200/childcare-family";

    /// <summary>Gets or sets the days a personal link stays valid.</summary>
    public int FamilyTokenDays { get; set; } = 90;
}
