// <copyright file="LoadUnitBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The bin of a load unit (Laravel "bin:id,code,barcode").
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The bin code.</param>
/// <param name="Barcode">The bin barcode.</param>
public sealed record LoadUnitBinDto(Guid Id, string Code, string Barcode);
