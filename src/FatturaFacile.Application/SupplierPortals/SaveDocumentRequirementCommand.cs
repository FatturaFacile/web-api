// <copyright file="SaveDocumentRequirementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Creates or changes a requirement.</summary>
/// <param name="Id">The identifier when changing.</param>
/// <param name="Input">The values.</param>
public sealed record SaveDocumentRequirementCommand(Guid? Id, DocumentRequirementInput Input) : IRequest<DocumentRequirementDto>;
