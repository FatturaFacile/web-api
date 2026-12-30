// <copyright file="CreateChildcareDocumentRequirementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Defines a form every child must return.</summary>
/// <param name="Name">The name.</param>
/// <param name="RequiresSignature">Whether a guardian signs it.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
public sealed record CreateChildcareDocumentRequirementCommand(string? Name, bool? RequiresSignature, bool? IsMandatory) : IRequest<ChildcareDocumentRequirementDto>;
