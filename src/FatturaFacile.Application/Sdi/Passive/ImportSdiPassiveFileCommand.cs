// <copyright file="ImportSdiPassiveFileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Passive;

/// <summary>
/// Reads a supplier FatturaPA (".xml" or CAdES ".xml.p7m") into received invoices, or only previews it.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The bytes of the file, <see langword="null"/> when none was uploaded.</param>
/// <param name="PreviewOnly">"1", "0", "true" or "false"; nothing is saved when true.</param>
public sealed record ImportSdiPassiveFileCommand(string? FileName, ReadOnlyMemory<byte>? Content, string? PreviewOnly)
    : ICommand<SdiPassiveImportDto>, ITransactionalRequest;
