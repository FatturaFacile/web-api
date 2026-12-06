// <copyright file="GetScimStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Reads the SCIM provisioning state of the active tenant.
/// </summary>
public sealed record GetScimStatusQuery : IQuery<ScimStatusDto>;
