// <copyright file="UpdateRevisionComplianceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Records the dossier and the compliance flags of a revision.</summary>
public sealed record UpdateRevisionComplianceCommand : ICommand<ComplianceEvaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the revision.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the strategy code.</summary>
    public Optional<string?> StrategyCode { get; init; }

    /// <summary>Gets the dossier code.</summary>
    public Optional<string?> DossierCode { get; init; }

    /// <summary>Gets the machinery rules reference.</summary>
    public Optional<string?> MachineryDirectiveRef { get; init; }

    /// <summary>Gets the CE declaration state.</summary>
    public Optional<string?> CeDeclarationStatus { get; init; }

    /// <summary>Gets the UKCA declaration state.</summary>
    public Optional<string?> UkcaDeclarationStatus { get; init; }

    /// <summary>Gets the Swiss machinery flag.</summary>
    public Optional<bool?> OmacchMraChEuCompliant { get; init; }

    /// <summary>Gets the RoHS and REACH flag.</summary>
    public Optional<bool?> RohsAndReachCompliant { get; init; }

    /// <summary>Gets the conflict minerals flag.</summary>
    public Optional<bool?> ConflictMineralsCompliant { get; init; }

    /// <summary>Gets the technical file reference.</summary>
    public Optional<string?> TechnicalFileRef { get; init; }

    /// <summary>Gets the checklist.</summary>
    public Optional<IReadOnlyList<ChecklistEntryInput>?> ChecklistItemsJson { get; init; }
}
