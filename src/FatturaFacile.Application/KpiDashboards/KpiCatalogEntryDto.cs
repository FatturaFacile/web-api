// <copyright file="KpiCatalogEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An indicator of the widget picker.</summary>
/// <param name="KpiCode">The code.</param>
/// <param name="RoleCode">The role cockpit.</param>
/// <param name="WidgetType">The default visualisation.</param>
/// <param name="IsMonetary">Whether it is an amount of money.</param>
/// <param name="IsStock">Whether it is a position at a date.</param>
/// <param name="SourceDocumentType">The documents behind it.</param>
/// <param name="TitleKey">The translation key of the title.</param>
/// <param name="DescriptionKey">The translation key of the description.</param>
public sealed record KpiCatalogEntryDto(string KpiCode, string RoleCode, string WidgetType, bool IsMonetary, bool IsStock, string SourceDocumentType, string TitleKey, string DescriptionKey);
