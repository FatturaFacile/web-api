// <copyright file="GetAccessReviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Every member with roles, last activity and an inactivity flag.</summary>
public sealed record GetAccessReviewQuery : IRequest<IReadOnlyList<AccessReviewRowDto>>;
