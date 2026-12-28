// <copyright file="GetPermissionCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The permission catalogue.</summary>
public sealed record GetPermissionCatalogQuery : IRequest<PermissionCatalogDto>;
