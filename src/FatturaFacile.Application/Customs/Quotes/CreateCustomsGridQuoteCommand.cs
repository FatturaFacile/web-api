// <copyright file="CreateCustomsGridQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Quotes a dossier from the tariff grid of its service.</summary>
public sealed record CreateCustomsGridQuoteCommand : ICommand<CustomsQuoteDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the grid to use; the valid one of the service when none.</summary>
    public Optional<Guid?> TariffGridId { get; init; }
}
