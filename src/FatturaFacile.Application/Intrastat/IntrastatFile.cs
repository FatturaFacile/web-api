// <copyright file="IntrastatFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A declaration file ready to be sent to the customs agency.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The content of the file.</param>
/// <param name="Sha256">The SHA-256 digest of the content, in lower case hexadecimal.</param>
public sealed record IntrastatFile(string FileName, ReadOnlyMemory<byte> Content, string Sha256);
