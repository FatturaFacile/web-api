// <copyright file="StatementFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// A rendered statement document.
/// </summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The suggested file name.</param>
#pragma warning disable CA1819 // The record carries the rendered bytes of a file.
public sealed record StatementFile(byte[] Content, string ContentType, string FileName);
#pragma warning restore CA1819
