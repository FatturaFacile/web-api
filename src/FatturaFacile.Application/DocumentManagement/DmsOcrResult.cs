// <copyright file="DmsOcrResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What an OCR engine made of a file.</summary>
/// <param name="Engine">The name of the engine.</param>
/// <param name="PageCount">The number of pages that were read.</param>
/// <param name="Confidence">The confidence of the engine, from 0 to 100.</param>
/// <param name="Text">The recognised text, or <see langword="null"/> when the engine failed.</param>
/// <param name="FailureReason">Why the engine failed, or <see langword="null"/> when it read the file.</param>
public sealed record DmsOcrResult(string Engine, int PageCount, decimal Confidence, string? Text, string? FailureReason);
