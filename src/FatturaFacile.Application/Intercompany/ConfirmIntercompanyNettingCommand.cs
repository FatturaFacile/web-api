// <copyright file="ConfirmIntercompanyNettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Applies a draft netting.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record ConfirmIntercompanyNettingCommand(Guid Id) : IRequest<IntercompanyNettingRunDto>
{
    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
