// <copyright file="PrintMinutesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Renders minutes as PDF.</summary>
/// <param name="Id">The minutes.</param>
public sealed record PrintMinutesQuery(Guid Id)
    : IRequest<AssociationFileDto>;
