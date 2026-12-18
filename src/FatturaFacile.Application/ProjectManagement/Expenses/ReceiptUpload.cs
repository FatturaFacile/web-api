// <copyright file="ReceiptUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>An uploaded receipt.</summary>
/// <param name="FileName">The file name as sent.</param>
/// <param name="Content">The content.</param>
public sealed record ReceiptUpload(string FileName, ReadOnlyMemory<byte> Content);
