// <copyright file="WageMinimumInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The minimum wage of a level and category of a construction agreement, as sent by a client.</summary>
public sealed record WageMinimumInput
{
    /// <summary>Gets the monthly minimum wage.</summary>
    public Optional<decimal?> Monthly { get; init; }

    /// <summary>Gets the hourly minimum wage.</summary>
    public Optional<decimal?> Hourly { get; init; }
}
