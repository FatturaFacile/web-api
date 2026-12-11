// <copyright file="UpdateReturnsSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Changes the return window ("PUT /api/v1/returns/settings").
/// </summary>
public sealed record UpdateReturnsSettingsCommand : ICommand<ReturnsSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the days after the date of the invoice (or order) a customer can still return goods (required, 0 to 3650).</summary>
    public Optional<int?> ReturnWindowDays { get; init; }
}
