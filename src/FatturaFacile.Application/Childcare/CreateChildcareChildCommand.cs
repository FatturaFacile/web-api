// <copyright file="CreateChildcareChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Enrols a child.</summary>
/// <param name="Fields">The values.</param>
public sealed record CreateChildcareChildCommand(ChildcareChildFields Fields) : IRequest<ChildcareChildDto>;
