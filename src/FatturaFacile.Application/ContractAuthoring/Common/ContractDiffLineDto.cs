// <copyright file="ContractDiffLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A line of the difference between two versions of a contract text.
/// </summary>
/// <param name="Type">The change: equal, added or removed.</param>
/// <param name="Text">The line.</param>
public sealed record ContractDiffLineDto(string Type, string Text);
