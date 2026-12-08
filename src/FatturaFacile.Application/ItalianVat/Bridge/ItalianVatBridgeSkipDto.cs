// <copyright file="ItalianVatBridgeSkipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// A group that was not recorded.
/// </summary>
/// <param name="Code">The Italian VAT error code (translated under "italian_vat.errors.").</param>
/// <param name="Params">What was skipped.</param>
public sealed record ItalianVatBridgeSkipDto(string Code, ItalianVatBridgeSkipParametersDto Params);
