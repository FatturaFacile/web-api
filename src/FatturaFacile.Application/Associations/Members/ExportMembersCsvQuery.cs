// <copyright file="ExportMembersCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Exports the people of the registry, without health data.</summary>
/// <param name="Filter">The filters.</param>
public sealed record ExportMembersCsvQuery(MemberFilter Filter) : IRequest<AssociationFileDto>;
