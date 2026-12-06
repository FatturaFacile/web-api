// <copyright file="DsarErasureResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The outcome (or the preview) of the erasure of a data subject.
/// </summary>
/// <param name="DryRun">Whether nothing was changed.</param>
/// <param name="Status">The status the request has (or would get).</param>
/// <param name="FiscalLock">The records a statutory retention duty protects.</param>
/// <param name="ToAnonymize">The rows anonymized (or that would be) per table.</param>
/// <param name="Protected">The protected records.</param>
/// <param name="RefusalLegalJustification">The legal justification of a partial refusal.</param>
public sealed record DsarErasureResultDto(
    bool DryRun,
    string Status,
    FiscalLockReport FiscalLock,
    IReadOnlyList<ErasedTable> ToAnonymize,
    IReadOnlyList<FiscalLockRecord> Protected,
    string? RefusalLegalJustification);
