// <copyright file="VlmRequestDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// The lift of a request in brief.
/// </summary>
/// <param name="Id">The lift.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Vendor">The maker.</param>
public sealed record VlmRequestDeviceDto(Guid Id, string Code, string Name, string Vendor);
