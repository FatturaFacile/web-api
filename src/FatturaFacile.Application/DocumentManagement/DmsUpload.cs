// <copyright file="DmsUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A file sent to the document manager.</summary>
/// <param name="FileName">The name the client gave the file.</param>
/// <param name="Content">The content.</param>
public sealed record DmsUpload(string FileName, ReadOnlyMemory<byte> Content);
