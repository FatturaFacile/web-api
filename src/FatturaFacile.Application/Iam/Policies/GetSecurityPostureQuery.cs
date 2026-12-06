// <copyright file="GetSecurityPostureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Scores the security posture of the active tenant.
/// </summary>
public sealed record GetSecurityPostureQuery : IQuery<SecurityPostureDto>;
