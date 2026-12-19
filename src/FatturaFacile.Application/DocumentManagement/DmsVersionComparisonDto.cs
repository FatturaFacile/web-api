// <copyright file="DmsVersionComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Two versions of a document side by side.</summary>
/// <param name="From">The first version.</param>
/// <param name="To">The second version.</param>
/// <param name="SameContent">Whether both files have the same hash.</param>
/// <param name="SameName">Whether both files have the same name.</param>
/// <param name="SameType">Whether both files have the same content type.</param>
/// <param name="SizeDelta">The size of the second file minus the size of the first, in bytes.</param>
public sealed record DmsVersionComparisonDto(DmsDocumentVersionDto From, DmsDocumentVersionDto To, bool SameContent, bool SameName, bool SameType, long SizeDelta);
