// <copyright file="CertificateLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// A centred line of the certificate.
/// </summary>
/// <param name="Text">The text.</param>
/// <param name="Size">The font size in points.</param>
/// <param name="Baseline">The distance of the baseline from the bottom of the page.</param>
public sealed record CertificateLine(string Text, int Size, int Baseline);
