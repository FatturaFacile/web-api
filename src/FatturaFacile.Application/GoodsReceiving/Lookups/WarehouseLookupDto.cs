// <copyright file="WarehouseLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// A warehouse the goods can be received into.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record WarehouseLookupDto(Guid Id, string Code, string Name);
