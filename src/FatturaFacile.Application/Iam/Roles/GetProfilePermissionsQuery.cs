// <copyright file="GetProfilePermissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The permissions of the signed-in member.</summary>
public sealed record GetProfilePermissionsQuery : IRequest<ProfilePermissionsDto>;
