// <copyright file="VerifyCapaEffectivenessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Records the effectiveness check of a completed action.</summary>
public sealed record VerifyCapaEffectivenessCommand : ICommand<CapaActionDto>, ITransactionalRequest
{
    /// <summary>Gets the action.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the result: effective or not_effective.</summary>
    public Optional<string?> Result { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets a value indicating whether a follow-up action is raised for an ineffective one.</summary>
    public Optional<bool?> RaiseFollowUp { get; init; }

    /// <summary>Gets the due date of the follow-up action.</summary>
    public Optional<DateOnly?> FollowUpDueDate { get; init; }
}
