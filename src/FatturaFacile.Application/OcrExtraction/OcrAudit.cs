// <copyright file="OcrAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Writes the audit trail of the extraction jobs.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class OcrAudit(IAuditLedger ledger)
{
    /// <summary>The module of the audit entries.</summary>
    public const string ModuleCode = "OCR_EXTRACTION";

    /// <summary>A job was queued.</summary>
    public const string Queued = "OCR_JOB_QUEUED";

    /// <summary>A picture was captured.</summary>
    public const string Captured = "OCR_JOB_CAPTURED";

    /// <summary>An attachment of an e-mail was received.</summary>
    public const string EmailReceived = "OCR_JOB_EMAIL_RECEIVED";

    /// <summary>A job was read again.</summary>
    public const string Rerun = "OCR_JOB_RERUN";

    /// <summary>A review was saved as a draft.</summary>
    public const string DraftSaved = "OCR_JOB_DRAFT_SAVED";

    /// <summary>A document was confirmed.</summary>
    public const string Confirmed = "OCR_JOB_CONFIRMED";

    /// <summary>A document was rejected.</summary>
    public const string Rejected = "OCR_JOB_REJECTED";

    /// <summary>The configuration was changed.</summary>
    public const string ConfigurationUpdated = "OCR_CONFIGURATION_UPDATED";

    /// <summary>Records an event of a job.</summary>
    /// <param name="action">The action.</param>
    /// <param name="job">The job.</param>
    /// <param name="details">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendJobAsync(string action, OcrExtractionJob job, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(job);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(OcrExtractionJob), job.Id.ToString("D"), Before: null, details), cancellationToken);
    }

    /// <summary>Records a change of the configuration.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="details">What changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendConfigurationAsync(OcrConfiguration configuration, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, ConfigurationUpdated, nameof(OcrConfiguration), configuration.Id.ToString("D"), Before: null, details), cancellationToken);
    }
}
