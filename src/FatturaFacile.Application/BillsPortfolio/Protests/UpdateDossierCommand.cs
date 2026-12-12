// <copyright file="UpdateDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Follows the recovery of a protest case.</summary>
public sealed record UpdateDossierCommand : ICommand<DossierDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the recovery status.</summary>
    public Optional<string?> RecoveryStatus { get; init; }

    /// <summary>Gets the notary.</summary>
    public Optional<string?> NotaryName { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
