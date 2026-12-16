// <copyright file="LiquidityFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>A file the liquidity planning produces.</summary>
/// <param name="FileName">The name the file is offered under.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record LiquidityFileDto(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
