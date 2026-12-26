// <copyright file="RunMdmBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Runs a queued batch in the current tenant.</summary>
/// <param name="Enrich">Whether to enrich.</param>
/// <param name="ScanDuplicates">Whether to scan.</param>
public sealed record RunMdmBatchCommand(bool Enrich, bool ScanDuplicates) : IRequest<int>;
