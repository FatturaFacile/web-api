// <copyright file="ItalianVatBridgeSkipParametersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// What a skipped group is.
/// </summary>
/// <param name="Source">The source type.</param>
/// <param name="Id">The source record.</param>
/// <param name="Rate">The VAT rate.</param>
public sealed record ItalianVatBridgeSkipParametersDto(string Source, Guid Id, string Rate);
