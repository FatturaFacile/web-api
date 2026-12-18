// <copyright file="DownloadOwnDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Downloads a visible document of the own personnel file.</summary>
/// <param name="Id">The document.</param>
public sealed record DownloadOwnDocumentQuery(Guid Id) : IRequest<EmployeeDocumentContent>;
