// <copyright file="OcrProviderInfoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An engine a company can choose.</summary>
/// <param name="Name">The name of the engine.</param>
/// <param name="Available">True when this installation can run the engine.</param>
public sealed record OcrProviderInfoDto(string Name, bool Available);
