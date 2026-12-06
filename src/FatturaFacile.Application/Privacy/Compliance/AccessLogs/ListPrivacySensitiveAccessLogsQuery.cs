// <copyright file="ListPrivacySensitiveAccessLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.AccessLogs;

/// <summary>
/// Lists the latest 200 lines of the sensitive data access log, newest first ("GET /api/v1/settings/privacy/sensitive-access-logs").
/// </summary>
public sealed record ListPrivacySensitiveAccessLogsQuery : IQuery<IReadOnlyList<PrivacySensitiveAccessLogDto>>;
