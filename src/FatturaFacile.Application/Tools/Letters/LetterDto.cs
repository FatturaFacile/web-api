// <copyright file="LetterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>A checked letter.</summary>
/// <param name="Issues">What is missing or wrong, see <see cref="LetterIssues"/> and the codes of the payment slip.</param>
/// <param name="FileName">The name of the PDF file.</param>
public sealed record LetterDto(IReadOnlyList<string> Issues, string FileName);
