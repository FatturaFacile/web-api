// <copyright file="GetPublicStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The public status page; nothing tenant-specific is in it.</summary>
public sealed record GetPublicStatusQuery : IRequest<PublicStatusDto>;
