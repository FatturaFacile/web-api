// <copyright file="SaveShiftTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Creates a shift template or replaces an existing one.</summary>
public sealed record SaveShiftTemplateCommand : ICommand<RosterTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the template to replace, or null to create one.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the code, unique in the company.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name per language: it, de, fr and en.</summary>
    public IReadOnlyDictionary<string, string?>? Name { get; init; }

    /// <summary>Gets the local start (HH:mm).</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the local end (HH:mm); at or before the start it falls on the next day.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the unpaid break in minutes (default 0).</summary>
    public int? BreakMinutes { get; init; }

    /// <summary>Gets the display color, #RRGGBB (default #1890FF).</summary>
    public string? ColorHex { get; init; }

    /// <summary>Gets a value indicating whether the night surcharge applies (default true).</summary>
    public bool? NightSurchargeApplicable { get; init; }

    /// <summary>Gets a value indicating whether the shift is an on-call duty (default false).</summary>
    public bool? IsOnCall { get; init; }

    /// <summary>Gets a value indicating whether the template can be used for new shifts (default true).</summary>
    public bool? IsActive { get; init; }
}
