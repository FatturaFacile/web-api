// <copyright file="AiJobLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The bounds of the "limit" field the endpoints that run an AI job share (Laravel "RunAiJobRequest").
/// </summary>
public static class AiJobLimits
{
    /// <summary>The fewest items a job may be limited to.</summary>
    public const int Min = 1;

    /// <summary>The most items a job may be limited to.</summary>
    public const int Max = 500;
}
