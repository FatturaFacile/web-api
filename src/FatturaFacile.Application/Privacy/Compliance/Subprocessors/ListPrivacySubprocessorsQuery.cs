// <copyright file="ListPrivacySubprocessorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// Lists the subprocessors, by name ("GET /api/v1/settings/privacy/subprocessors").
/// </summary>
public sealed record ListPrivacySubprocessorsQuery : IQuery<IReadOnlyList<PrivacySubprocessorDto>>;
