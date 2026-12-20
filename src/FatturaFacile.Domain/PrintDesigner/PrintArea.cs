// <copyright file="PrintArea.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The position and size of an element of a layout, in millimetres from the top left corner of the sheet.</summary>
/// <param name="X">The left edge.</param>
/// <param name="Y">The top edge.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct PrintArea(double X, double Y, double Width, double Height);
