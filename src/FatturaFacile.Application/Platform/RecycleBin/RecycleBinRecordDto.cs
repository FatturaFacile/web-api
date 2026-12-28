// <copyright file="RecycleBinRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>A deleted record.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Type">The type.</param>
/// <param name="Label">A readable name.</param>
/// <param name="DeletedAt">When it was deleted.</param>
/// <param name="Purgeable">Whether it can be destroyed.</param>
public sealed record RecycleBinRecordDto(Guid Id, string Type, string Label, DateTime? DeletedAt, bool Purgeable);
