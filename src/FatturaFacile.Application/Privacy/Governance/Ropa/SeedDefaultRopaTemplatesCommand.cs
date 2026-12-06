// <copyright file="SeedDefaultRopaTemplatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Seeds the default processing activities and retention rules, skipping those that exist ("POST
/// /api/v1/privacy/ropa/seed-defaults").
/// </summary>
public sealed record SeedDefaultRopaTemplatesCommand : ICommand<RopaSeedResultDto>, ITransactionalRequest;
