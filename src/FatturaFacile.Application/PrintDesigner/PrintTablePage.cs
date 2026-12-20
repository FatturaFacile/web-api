// <copyright file="PrintTablePage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The rows of a table on one page.</summary>
/// <param name="FirstRow">The index of the first document line on the page.</param>
/// <param name="RowCount">The number of document lines on the page.</param>
/// <param name="BroughtForward">Whether the page starts with the brought-forward row.</param>
/// <param name="CarriedForward">Whether the page ends with the carried-forward row.</param>
internal sealed record PrintTablePage(int FirstRow, int RowCount, bool BroughtForward, bool CarriedForward);
