// <copyright file="ListChildcareDocumentRequirementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the forms every child must return, by name.</summary>
public sealed record ListChildcareDocumentRequirementsQuery : IRequest<IReadOnlyList<ChildcareDocumentRequirementDto>>;
