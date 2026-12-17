// <copyright file="ListDocumentDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Lists the documents delivered to an employee.</summary>
/// <param name="Id">The employee.</param>
public sealed record ListDocumentDeliveriesQuery(Guid Id) : IRequest<IReadOnlyList<DocumentDeliveryDto>>;
