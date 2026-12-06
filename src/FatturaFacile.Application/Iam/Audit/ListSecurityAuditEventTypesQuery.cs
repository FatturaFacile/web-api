// <copyright file="ListSecurityAuditEventTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Lists the event types of the security audit trail, to build a filter.
/// </summary>
public sealed record ListSecurityAuditEventTypesQuery : IQuery<IReadOnlyList<SecurityAuditEventTypeDto>>;
