// <copyright file="GetIntrastatDeclarationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Reads a declaration with its lines.</summary>
/// <param name="Id">The declaration.</param>
public sealed record GetIntrastatDeclarationQuery(Guid Id) : IRequest<IntrastatDeclarationDto>;
