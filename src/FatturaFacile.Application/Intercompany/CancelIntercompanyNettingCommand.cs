// <copyright file="CancelIntercompanyNettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Cancels a draft netting.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record CancelIntercompanyNettingCommand(Guid Id) : IRequest<IntercompanyNettingRunDto>
{
    /// <summary>Gets why.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
