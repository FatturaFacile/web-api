// <copyright file="GetRemoteWorkSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Reads the remote work summary of an employee.</summary>
/// <param name="Id">The employee.</param>
public sealed record GetRemoteWorkSummaryQuery(Guid Id) : IRequest<RemoteWorkSummaryDto>;
