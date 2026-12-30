// <copyright file="GetApiKeyScopesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Gets the scopes and the limits of the API keys.</summary>
public sealed record GetApiKeyScopesQuery : IRequest<ApiKeyScopesDto>;
