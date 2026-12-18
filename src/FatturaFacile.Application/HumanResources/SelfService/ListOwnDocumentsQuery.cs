// <copyright file="ListOwnDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Lists the documents of the own personnel file that the employee may see.</summary>
public sealed record ListOwnDocumentsQuery : IRequest<IReadOnlyList<EmployeeDocumentDto>>;
