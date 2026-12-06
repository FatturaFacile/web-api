// <copyright file="PrivacyAvailableTableDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// A table that can have a retention policy.
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="Label">The display name.</param>
/// <param name="PersonalColumns">The columns that are anonymised.</param>
/// <param name="AgeColumn">The timestamp column the rows age out by.</param>
public sealed record PrivacyAvailableTableDto(string EntryKey, string Label, IReadOnlyList<string> PersonalColumns, string? AgeColumn);
