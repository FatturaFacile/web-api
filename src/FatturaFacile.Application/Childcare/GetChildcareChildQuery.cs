// <copyright file="GetChildcareChildQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Shows a child.</summary>
/// <param name="Id">The child.</param>
public sealed record GetChildcareChildQuery(Guid Id) : IRequest<ChildcareChildDto>;
