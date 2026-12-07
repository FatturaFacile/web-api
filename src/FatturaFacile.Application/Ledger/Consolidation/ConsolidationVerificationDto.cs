// <copyright file="ConsolidationVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The result of the verification of a consolidation run (Laravel "ConsolidationRunController@verify"): whether the inputs of the group
/// are the ones the run was made from, and whether the run balances.
/// </summary>
/// <param name="RunId">The run.</param>
/// <param name="IsValid">Whether the inputs are unchanged and the run balances.</param>
/// <param name="IsLocked">Whether the run is locked.</param>
/// <param name="InputsUnchanged">Whether the fingerprint of the current inputs is the one of the run.</param>
/// <param name="IsBalanced">Whether the debits of the consolidated figures equal the credits.</param>
/// <param name="StoredFingerprint">The fingerprint the run was made from.</param>
/// <param name="CurrentFingerprint">The fingerprint of the inputs now.</param>
/// <param name="Issues">The codes of the problems found: "inputs_changed" and "unbalanced".</param>
public sealed record ConsolidationVerificationDto(
    Guid RunId,
    bool IsValid,
    bool IsLocked,
    bool InputsUnchanged,
    bool IsBalanced,
    string StoredFingerprint,
    string CurrentFingerprint,
    IReadOnlyList<string> Issues);
