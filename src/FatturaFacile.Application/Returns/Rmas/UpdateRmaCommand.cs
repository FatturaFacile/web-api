// <copyright file="UpdateRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Changes a requested return ("PUT /api/v1/returns/rmas/{id}", Laravel "RmaService::update"): the customer and the source document
/// are fixed.
/// </summary>
public sealed record UpdateRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the day of the request.</summary>
    public Optional<DateOnly?> RequestedOn { get; init; }

    /// <summary>Gets a value indicating whether an approver accepts the return after its window.</summary>
    public Optional<bool?> OverrideWindow { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines, which replace the current ones when sent.</summary>
    public Optional<IReadOnlyList<RmaLineInput>?> Lines { get; init; }
}
