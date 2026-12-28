// <copyright file="ScanGovSodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Compares every active membership with the active rules and updates the register.</summary>
public sealed record ScanGovSodCommand
    : ICommand<GovSodScanResultDto>, ITransactionalRequest;
