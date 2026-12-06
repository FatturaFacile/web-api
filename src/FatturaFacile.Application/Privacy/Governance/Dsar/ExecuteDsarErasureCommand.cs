// <copyright file="ExecuteDsarErasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Executes (or previews) the erasure of an erasure request ("POST /api/v1/privacy/dsar/{id}/execute-erasure").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="DryRun">Whether to only preview the effect.</param>
public sealed record ExecuteDsarErasureCommand(Guid Id, bool DryRun) : ICommand<DsarErasureResultDto>, ITransactionalRequest;
