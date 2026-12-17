// <copyright file="NcrDocumentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The documents a disposition created.</summary>
/// <param name="ReworkOrderId">The production order of the rework.</param>
/// <param name="ScrapWriteoffId">The inventory adjustment of the write-off.</param>
/// <param name="SupplierReturnId">The purchase return.</param>
public sealed record NcrDocumentsDto(Guid? ReworkOrderId, Guid? ScrapWriteoffId, Guid? SupplierReturnId);
