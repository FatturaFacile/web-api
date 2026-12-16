// <copyright file="GetLeaseScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The schedule in force, or the rows one version produced.</summary>
/// <param name="Id">The lease.</param>
/// <param name="VersionNumber">The version, if only its rows are wanted.</param>
public sealed record GetLeaseScheduleQuery(Guid Id, int? VersionNumber) : IQuery<IReadOnlyList<LeaseLineDto>>;
