// <copyright file="CompileOssReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Compiles the OSS or IOSS return of a quarter ("2026-Q1") from the ledger.</summary>
public sealed record CompileOssReturnCommand : IRequest<OssReturnDto>
{
    /// <summary>Gets the scheme.</summary>
    public string? RegimeType { get; init; }

    /// <summary>Gets the quarter.</summary>
    public string? QuarterPeriod { get; init; }
}
