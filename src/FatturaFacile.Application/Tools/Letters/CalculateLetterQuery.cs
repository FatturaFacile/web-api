// <copyright file="CalculateLetterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Checks a letter; nothing is stored.</summary>
/// <param name="Input">What was entered.</param>
public sealed record CalculateLetterQuery(LetterInput Input) : IRequest<LetterDto>;
