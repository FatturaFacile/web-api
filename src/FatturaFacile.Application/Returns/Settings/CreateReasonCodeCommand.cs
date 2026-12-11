// <copyright file="CreateReasonCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Adds a reason code ("POST /api/v1/returns/reason-codes").
/// </summary>
public sealed record CreateReasonCodeCommand : ICommand<ReasonCodeDto>, ITransactionalRequest
{
    /// <summary>Gets the code (required: lowercase letters, digits and underscores, at most 40 characters).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the label (required, at most 120 characters).</summary>
    public Optional<string?> Label { get; init; }

    /// <summary>Gets a value indicating whether the reason is a defect of the goods (default false).</summary>
    public Optional<bool?> IsDefect { get; init; }

    /// <summary>Gets a value indicating whether a new return can use the code (default true).</summary>
    public Optional<bool?> IsActive { get; init; }
}
