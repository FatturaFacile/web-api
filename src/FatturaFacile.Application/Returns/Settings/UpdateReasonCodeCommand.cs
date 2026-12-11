// <copyright file="UpdateReasonCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Changes the label and the flags of a reason code, the code is fixed once created ("PUT /api/v1/returns/reason-codes/{id}").
/// </summary>
public sealed record UpdateReasonCodeCommand : ICommand<ReasonCodeDto>, ITransactionalRequest
{
    /// <summary>Gets the reason code.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the label (at most 120 characters).</summary>
    public Optional<string?> Label { get; init; }

    /// <summary>Gets a value indicating whether the reason is a defect of the goods.</summary>
    public Optional<bool?> IsDefect { get; init; }

    /// <summary>Gets a value indicating whether a new return can use the code.</summary>
    public Optional<bool?> IsActive { get; init; }
}
