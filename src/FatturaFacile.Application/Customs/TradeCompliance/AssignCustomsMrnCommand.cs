// <copyright file="AssignCustomsMrnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Records the movement reference number customs gave a declaration.</summary>
public sealed record AssignCustomsMrnCommand : ICommand<CustomsDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public Optional<string?> Mrn { get; init; }
}
