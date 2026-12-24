// <copyright file="GetCustomsDeclarationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Reads a declaration with its lines.</summary>
/// <param name="Id">The declaration.</param>
public sealed record GetCustomsDeclarationQuery(Guid Id) : IRequest<CustomsDeclarationDto>;
