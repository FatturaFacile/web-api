// <copyright file="GetDeclarationOfIntentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Gets a declaration of intent ("GET /api/v1/invoicing/declarations-of-intent/{id}").
/// </summary>
/// <param name="Id">The declaration identifier.</param>
public sealed record GetDeclarationOfIntentQuery(Guid Id) : IQuery<DeclarationOfIntentDto>;
