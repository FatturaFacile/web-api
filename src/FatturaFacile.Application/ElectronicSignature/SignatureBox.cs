// <copyright file="SignatureBox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The box of a page where the signature of a recipient is drawn, in fractions of the page.</summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="X">The left edge, from 0 to 1.</param>
/// <param name="Y">The top edge, from 0 to 1.</param>
/// <param name="Width">The width, from 0.05 to 1.</param>
/// <param name="Height">The height, from 0.03 to 1.</param>
public sealed record SignatureBox(int? Page, double? X, double? Y, double? Width, double? Height);
