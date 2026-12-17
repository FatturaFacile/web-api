// <copyright file="ImportBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Checks, and optionally commits, the rows of an imported bill of materials.</summary>
public sealed record ImportBomCommand : ICommand<BomImportResultDto>, ITransactionalRequest
{
    /// <summary>Gets the produced item code.</summary>
    public Optional<string?> ProductCode { get; init; }

    /// <summary>Gets the name of the draft.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets a value indicating whether only the report is wanted.</summary>
    public Optional<bool?> DryRun { get; init; }

    /// <summary>Gets the rows.</summary>
    public Optional<IReadOnlyList<BomImportRowInput>?> Rows { get; init; }
}
