// <copyright file="ListSalCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Lists the SAL certificates of a project in the order they were drafted.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record ListSalCertificatesQuery(Guid ProjectId) : IQuery<IReadOnlyList<SalCertificateDto>>;
