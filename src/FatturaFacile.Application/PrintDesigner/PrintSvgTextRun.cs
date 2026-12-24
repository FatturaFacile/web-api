// <copyright file="PrintSvgTextRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A run of characters of a text element with one style, already placed.</summary>
/// <param name="Element">The element the run belongs to (text or tspan).</param>
/// <param name="Style">The style of the run.</param>
/// <param name="Lines">The lines of the glyphs in the user units of the text element.</param>
internal sealed record PrintSvgTextRun(XElement Element, PrintSvgStyle Style, List<List<(double X, double Y)>> Lines);
