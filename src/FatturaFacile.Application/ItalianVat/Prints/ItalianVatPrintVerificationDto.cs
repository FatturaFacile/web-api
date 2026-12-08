// <copyright file="ItalianVatPrintVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// The result of the verification of a print.
/// </summary>
/// <param name="Intact">Whether the lines still match the print.</param>
/// <param name="ExpectedHash">The hash recorded at printing time.</param>
/// <param name="ActualHash">The hash of the lines now.</param>
/// <param name="ExpectedCount">The number of printed lines.</param>
/// <param name="ActualCount">The number of lines now.</param>
public sealed record ItalianVatPrintVerificationDto(bool Intact, string ExpectedHash, string ActualHash, int ExpectedCount, int ActualCount);
