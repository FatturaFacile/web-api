// <copyright file="GenerateDsarPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Builds the portable data package of a request whose identity is verified ("POST
/// /api/v1/privacy/dsar/{id}/generate-package"). Unlike Laravel, which queues a job, the package is built at once.
/// </summary>
/// <param name="Id">The request identifier.</param>
public sealed record GenerateDsarPackageCommand(Guid Id) : ICommand<DsarRequestDto>, ITransactionalRequest;
