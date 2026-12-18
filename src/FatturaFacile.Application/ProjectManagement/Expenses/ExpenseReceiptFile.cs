// <copyright file="ExpenseReceiptFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>A receipt to download.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The content.</param>
public sealed record ExpenseReceiptFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
