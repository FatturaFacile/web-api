// <copyright file="PreservationBatchActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The actions of the batches in the access log of the preservation archive.</summary>
public static class PreservationBatchActions
{
    /// <summary>The action of the reading of the GeBueV manifest.</summary>
    public const string Manifest = "batch_manifest";

    /// <summary>The action of the reading of the integrity audit report.</summary>
    public const string AuditReport = "batch_audit_report";

    /// <summary>The action of a periodic check.</summary>
    public const string PeriodicCheck = "periodic_check";
}
