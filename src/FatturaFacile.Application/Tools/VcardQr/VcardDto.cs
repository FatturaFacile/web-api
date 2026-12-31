// <copyright file="VcardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>A business card as a vCard 3.0, which is also the content of its QR code.</summary>
/// <param name="Vcard">The vCard with CRLF line ends and no final one, or <see langword="null"/> while there are issues.</param>
/// <param name="FileName">The suggested file name without extension.</param>
/// <param name="Printable">Whether every character can be printed on the card.</param>
/// <param name="Issues">What is missing or wrong, see <see cref="VcardIssues"/>.</param>
public sealed record VcardDto(string? Vcard, string FileName, bool Printable, IReadOnlyList<string> Issues);
