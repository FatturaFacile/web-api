// <copyright file="GenerateIntercompanyPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Generates and stores the consolidated package of a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GenerateIntercompanyPackageCommand(Guid RunId) : IRequest<IntercompanyPackageDto>
{
    /// <summary>Gets the reporting standard.</summary>
    public string? Standard { get; init; }
}
