// <copyright file="ListGovControlTestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the tests of a control, most recent first.</summary>
/// <param name="Id">The record.</param>
public sealed record ListGovControlTestsQuery(Guid Id) : IRequest<IReadOnlyList<GovControlTestDto>>;
