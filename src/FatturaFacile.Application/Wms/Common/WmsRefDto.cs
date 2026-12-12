// <copyright file="WmsRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The identifier, code and name of a record a WMS row points to: a warehouse or a carrier (Laravel "warehouse:id,code,name").
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record WmsRefDto(Guid Id, string Code, string Name);
