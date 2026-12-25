// <copyright file="DossierTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A table of a dossier export, with translated title and headers.</summary>
/// <param name="Name">The table code.</param>
/// <param name="Title">The title.</param>
/// <param name="Headers">The column headers.</param>
/// <param name="Rows">The cells.</param>
public sealed record DossierTable(string Name, string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<object?>> Rows);
