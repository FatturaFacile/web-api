// <copyright file="EbillConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Gateways;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// A connection test and the issuer it updated.
/// </summary>
/// <param name="Result">The outcome.</param>
/// <param name="Settings">The issuer.</param>
public sealed record EbillConnectionTestDto(EbillConnectionResult Result, EbillSettingDto Settings);
