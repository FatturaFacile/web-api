// <copyright file="ListOwnDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Lists the documents delivered to the current user.</summary>
public sealed record ListOwnDeliveriesQuery : IRequest<IReadOnlyList<DocumentDeliveryDto>>;
