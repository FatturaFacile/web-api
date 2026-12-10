// <copyright file="PayslipFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// The PDF of a document of the employee drawer.
/// </summary>
/// <param name="Content">The bytes of the PDF.</param>
/// <param name="FileName">The name the file is downloaded as.</param>
public sealed record PayslipFile(ReadOnlyMemory<byte> Content, string FileName);
