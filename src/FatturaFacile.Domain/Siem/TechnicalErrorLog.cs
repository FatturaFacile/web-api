// <copyright file="TechnicalErrorLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Siem;

/// <summary>A sanitized technical error of the API or a client (table "system_technical_error_logs").</summary>
public sealed class TechnicalErrorLog : IEntity, ITenantlessRecordEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the tenant; <see langword="null"/> before sign-in.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the W3C trace identifier.</summary>
    public string? TraceId { get; set; }

    /// <summary>Gets or sets the W3C span identifier.</summary>
    public string? SpanId { get; set; }

    /// <summary>Gets or sets the component, one of <see cref="ServiceComponents"/>.</summary>
    public string ServiceComponent { get; set; } = ServiceComponents.CoreApiLaravel;

    /// <summary>Gets or sets the severity, one of <see cref="ErrorSeverities"/>.</summary>
    public string Severity { get; set; } = ErrorSeverities.Error;

    /// <summary>Gets or sets the exception type.</summary>
    public string? ExceptionClass { get; set; }

    /// <summary>Gets or sets the redacted message.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Gets or sets the redacted stack trace.</summary>
    public string? StackTraceSanitized { get; set; }

    /// <summary>Gets or sets the request route.</summary>
    public string? RequestRoute { get; set; }

    /// <summary>Gets or sets the HTTP status.</summary>
    public int? HttpStatusCode { get; set; }

    /// <summary>Gets or sets the redacted context as a JSON object.</summary>
    public string? ContextJson { get; set; }

    /// <summary>Gets or sets the instant of the error (UTC).</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
