// <copyright file="GetSddMandateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Shows a mandate with its consent log.</summary>
/// <param name="Id">The mandate.</param>
public sealed record GetSddMandateQuery(Guid Id) : IQuery<SddMandateDto>;
