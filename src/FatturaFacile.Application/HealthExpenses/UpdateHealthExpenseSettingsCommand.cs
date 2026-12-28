// <copyright file="UpdateHealthExpenseSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Turns the flow on or off and saves the data of the subject; a value not sent keeps the stored one.</summary>
public sealed record UpdateHealthExpenseSettingsCommand : IRequest<HealthExpenseSettingDto>
{
    /// <summary>Gets whether the flow is enabled.</summary>
    public bool? IsEnabled { get; init; }

    /// <summary>Gets the kind of subject.</summary>
    public string? SubjectType { get; init; }

    /// <summary>Gets the fiscal code of the owner.</summary>
    public string? OwnerFiscalCode { get; init; }

    /// <summary>Gets the region code.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets the local health authority code.</summary>
    public string? AslCode { get; init; }

    /// <summary>Gets the structure code.</summary>
    public string? SsaCode { get; init; }
}
