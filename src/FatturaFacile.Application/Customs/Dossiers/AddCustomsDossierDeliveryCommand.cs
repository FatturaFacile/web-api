// <copyright file="AddCustomsDossierDeliveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Records a part of a split delivery; the parts cannot exceed the packages of the dossier.</summary>
public sealed record AddCustomsDossierDeliveryCommand : ICommand<CustomsDossierDeliveryDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the packages.</summary>
    public Optional<int?> Packages { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public Optional<decimal?> GrossWeightKg { get; init; }

    /// <summary>Gets the day of the delivery.</summary>
    public Optional<DateOnly?> DeliveredOn { get; init; }

    /// <summary>Gets who received the goods.</summary>
    public Optional<string?> Recipient { get; init; }
}
