// <copyright file="TaskItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The stock item of a task.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
public sealed record TaskItemDto(Guid Id, string Sku, string Name);
