// <copyright file="GetCandidateCvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads the stored CV of a candidate application.</summary>
/// <param name="Id">The application.</param>
public sealed record GetCandidateCvQuery(Guid Id) : IRequest<EmployeeDocumentContent>;
