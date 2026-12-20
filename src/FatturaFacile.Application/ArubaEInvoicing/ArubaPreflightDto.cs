// <copyright file="ArubaPreflightDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the checks of a file before it is handed to Aruba.</summary>
/// <param name="Valid">Whether the file passed every check.</param>
/// <param name="Problems">What is wrong with the file.</param>
public sealed record ArubaPreflightDto(bool Valid, IReadOnlyList<string> Problems);
