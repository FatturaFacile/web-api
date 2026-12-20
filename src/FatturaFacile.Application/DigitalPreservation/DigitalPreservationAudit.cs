// <copyright file="DigitalPreservationAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Writes what happens to the digital preservation batches in the audit ledger.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class DigitalPreservationAudit(IAuditLedger ledger)
{
    /// <summary>The module code of the entries.</summary>
    public const string ModuleCode = "DIGITAL_PRESERVATION";

    /// <summary>The action of the creation of a batch.</summary>
    public const string BatchCreated = "PRESERVATION_BATCH_CREATED";

    /// <summary>The action of the sealing of a batch.</summary>
    public const string BatchSealed = "PRESERVATION_BATCH_SEALED";

    /// <summary>The action of the dispatch of a batch to the conservator.</summary>
    public const string BatchDispatched = "PRESERVATION_BATCH_DISPATCHED";

    /// <summary>The action of the integrity check of a batch.</summary>
    public const string BatchVerified = "PRESERVATION_BATCH_VERIFIED";

    /// <summary>The action of a periodic check of a batch.</summary>
    public const string PeriodicCheckRun = "PRESERVATION_PERIODIC_CHECK_RUN";

    /// <summary>The action of the integrity check of one document of a batch.</summary>
    public const string ItemVerified = "PRESERVATION_ITEM_VERIFIED";

    /// <summary>The action of a change of the configuration.</summary>
    public const string ConfigurationUpdated = "PRESERVATION_CONFIGURATION_UPDATED";

    /// <summary>The action of the creation of a procedure dossier.</summary>
    public const string DossierCreated = "PRESERVATION_DOSSIER_CREATED";

    /// <summary>The action of the approval of a procedure dossier.</summary>
    public const string DossierApproved = "PRESERVATION_DOSSIER_APPROVED";

    /// <summary>Records a change of the configuration.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendConfigurationAsync(
        PreservationConfiguration configuration,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, ConfigurationUpdated, nameof(PreservationConfiguration), configuration.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records an event of a procedure dossier.</summary>
    /// <param name="action">The action.</param>
    /// <param name="dossier">The dossier.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendDossierAsync(
        string action,
        PreservationProcedureDossier dossier,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationProcedureDossier), dossier.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records an event of a batch.</summary>
    /// <param name="action">The action.</param>
    /// <param name="batch">The batch.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendBatchAsync(
        string action,
        PreservationBatch batch,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationBatch), batch.Id.ToString("D"), before, after), cancellationToken);
    }
}
