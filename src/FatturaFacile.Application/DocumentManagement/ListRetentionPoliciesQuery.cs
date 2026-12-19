// <copyright file="ListRetentionPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the retention policies by name.</summary>
public sealed record ListRetentionPoliciesQuery : IRequest<IReadOnlyList<DmsRetentionPolicyDto>>;
