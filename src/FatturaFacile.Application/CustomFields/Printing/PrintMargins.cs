// <copyright file="PrintMargins.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The margins of a sheet in millimetres.</summary>
/// <param name="Top">The top margin.</param>
/// <param name="Right">The right margin.</param>
/// <param name="Bottom">The bottom margin.</param>
/// <param name="Left">The left margin.</param>
public sealed record PrintMargins(double Top, double Right, double Bottom, double Left);
