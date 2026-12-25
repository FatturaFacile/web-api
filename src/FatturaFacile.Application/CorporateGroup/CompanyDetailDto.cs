// <copyright file="CompanyDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Companies;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A company with its sites and intercompany accounts.</summary>
public sealed record CompanyDetailDto : CompanyDto
{
    /// <summary>Gets the sites, by code.</summary>
    public IReadOnlyList<CompanySiteDto> Sites { get; init; } = [];

    /// <summary>Gets the intercompany accounts, when set.</summary>
    public CompanyAccountingSettingDto? AccountingSettings { get; init; }
}
