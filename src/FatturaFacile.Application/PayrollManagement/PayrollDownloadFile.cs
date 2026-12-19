// <copyright file="PayrollDownloadFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A file the payroll module hands to the client.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record PayrollDownloadFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
