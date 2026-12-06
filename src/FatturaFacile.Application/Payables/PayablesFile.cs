// <copyright file="PayablesFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A rendered payables document ready to download.
/// </summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The suggested file name.</param>
[SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "The rendered file is an immutable payload handed straight to the HTTP response.")]
public sealed record PayablesFile(byte[] Content, string ContentType, string FileName);
