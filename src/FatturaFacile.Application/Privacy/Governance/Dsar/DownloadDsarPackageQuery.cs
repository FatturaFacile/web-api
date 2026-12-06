// <copyright file="DownloadDsarPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Gets the portable data package of a request ("GET /api/v1/privacy/dsar/{id}/download-package"); 409 when it is not
/// ready.
/// </summary>
/// <param name="Id">The request identifier.</param>
public sealed record DownloadDsarPackageQuery(Guid Id) : IQuery<DsarPackageFile>;
