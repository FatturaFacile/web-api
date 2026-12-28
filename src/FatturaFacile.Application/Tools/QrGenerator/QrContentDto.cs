// <copyright file="QrContentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>The content of a QR code; the client draws it.</summary>
/// <param name="Payload">The content, or <see langword="null"/> while there are issues.</param>
/// <param name="Issues">What is missing or wrong, see <see cref="QrContentIssues"/>.</param>
public sealed record QrContentDto(string? Payload, IReadOnlyList<string> Issues);
