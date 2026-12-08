// <copyright file="UpdateItalianVatSectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Renames or deactivates a sectional ("PUT /api/v1/italian-vat/sections/{id}", Laravel "UpdateSectionRequest"). Code, register
/// and kind are part of the numbering and never change.
/// </summary>
/// <param name="Id">The sectional.</param>
public sealed record UpdateItalianVatSectionCommand(Guid Id) : ICommand<ItalianVatSectionDto>, ITransactionalRequest
{
    /// <summary>Gets the name, when sent.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the active flag, when sent.</summary>
    public Optional<bool?> IsActive { get; init; }
}
