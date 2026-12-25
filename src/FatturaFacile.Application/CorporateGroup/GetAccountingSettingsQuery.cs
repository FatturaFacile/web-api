// <copyright file="GetAccountingSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Reads the intercompany accounts of a company; <see langword="null"/> when none is set.</summary>
/// <param name="CompanyId">The company.</param>
public sealed record GetAccountingSettingsQuery(Guid CompanyId) : IQuery<CompanyAccountingSettingDto?>;
