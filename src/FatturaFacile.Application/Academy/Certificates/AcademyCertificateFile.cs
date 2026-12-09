// <copyright file="AcademyCertificateFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// The downloadable certificate.
/// </summary>
/// <param name="Content">The PDF bytes.</param>
/// <param name="FileName">The file name.</param>
public sealed record AcademyCertificateFile(ReadOnlyMemory<byte> Content, string FileName);
