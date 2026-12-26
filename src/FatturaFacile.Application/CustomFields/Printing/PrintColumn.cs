// <copyright file="PrintColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>A column of a table.</summary>
/// <param name="Header">The heading.</param>
/// <param name="Right">Whether the column is right aligned.</param>
public sealed record PrintColumn(string Header, bool Right);
