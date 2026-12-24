// <copyright file="CreateCustomsDeclarationFromDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Creates a draft declaration from a delivery note.</summary>
public sealed record CreateCustomsDeclarationFromDeliveryNoteCommand : ICommand<CustomsDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the delivery note.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the type of the declaration.</summary>
    public Optional<string?> DeclarationType { get; init; }
}
