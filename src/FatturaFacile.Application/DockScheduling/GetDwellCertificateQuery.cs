// <copyright file="GetDwellCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dwell certificate.</summary>
/// <param name="Id">The id.</param>
public sealed record GetDwellCertificateQuery(Guid Id) : IQuery<DockCertificateDto>;
