// <copyright file="FiscalClosureDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The device of a closure.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
public sealed record FiscalClosureDeviceDto(Guid Id, string Name);
