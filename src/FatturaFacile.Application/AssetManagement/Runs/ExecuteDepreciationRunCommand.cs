// <copyright file="ExecuteDepreciationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>
/// Depreciates every depreciable asset for a period and ledger, once per period; only the statutory ledger is posted to the general ledger,
/// on the last day of the period.
/// </summary>
public sealed record ExecuteDepreciationRunCommand : DepreciationRunFields, ICommand<DepreciationRunDto>, ITransactionalRequest;
