// <copyright file="CustomFieldBlockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A building block of a print template.</summary>
/// <param name="Props">The default properties.</param>
/// <param name="Documents">The document types that can use it.</param>
public sealed record CustomFieldBlockDto(IReadOnlyDictionary<string, object> Props, IReadOnlyList<string> Documents);
