// <copyright file="ReceiveInspectRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// Receives the returned goods and inspects them line by line (Laravel "ReceiveAndInspectRmaItemsCommand").
/// </summary>
public sealed record ReceiveInspectRmaCommand : ICommand<RmaAuthorizationDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel of the operator ("web" or "wms").</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the warehouse the goods are received in.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the lines of the receipt or inspection.</summary>
    public Optional<IReadOnlyList<RmaInspectionLineInput>?> Lines { get; init; }
}
