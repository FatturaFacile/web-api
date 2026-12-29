// <copyright file="UpdateChildcareChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Changes a child.</summary>
/// <param name="Id">The child.</param>
/// <param name="Fields">The values.</param>
public sealed record UpdateChildcareChildCommand(Guid Id, ChildcareChildFields Fields) : IRequest<ChildcareChildDto>;
