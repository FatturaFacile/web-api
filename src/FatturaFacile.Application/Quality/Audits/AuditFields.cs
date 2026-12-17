// <copyright file="AuditFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>The fields of an audit a client may send.</summary>
public abstract record AuditFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the scope.</summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> AuditType { get; init; }

    /// <summary>Gets the planned date.</summary>
    public Optional<DateOnly?> PlannedDate { get; init; }

    /// <summary>Gets the lead auditor.</summary>
    public Optional<Guid?> LeadAuditorId { get; init; }

    /// <summary>Gets the audited area or party.</summary>
    public Optional<string?> Auditee { get; init; }
}
