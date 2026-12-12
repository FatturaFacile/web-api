// <copyright file="TaskBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// A bin of a task.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
public sealed record TaskBinDto(Guid Id, string Code);
