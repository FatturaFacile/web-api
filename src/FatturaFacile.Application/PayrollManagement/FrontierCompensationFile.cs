// <copyright file="FrontierCompensationFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The CSV file of the cantonal financial compensation.</summary>
/// <param name="Content">The bytes of the file, with the byte order mark.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="Summary">The note that the layout is not an official format, in the language of the request.</param>
public sealed record FrontierCompensationFile(ReadOnlyMemory<byte> Content, string FileName, string Summary);
