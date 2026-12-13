// <copyright file="GetMandateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Reads a mandate.</summary>
/// <param name="Id">The mandate.</param>
public sealed record GetMandateQuery(Guid Id) : IQuery<MandateDto>;
