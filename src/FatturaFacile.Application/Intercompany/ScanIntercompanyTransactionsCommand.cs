// <copyright file="ScanIntercompanyTransactionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Mirrors the posted documents that have no link yet.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ScanIntercompanyTransactionsCommand(Guid GroupId) : IRequest<IntercompanyScanResultDto>
{
    /// <summary>Gets the first document date.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last document date.</summary>
    public DateOnly? To { get; init; }
}
