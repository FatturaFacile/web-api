// <copyright file="GetCalculatedMeasureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Reads one calculated measure.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetCalculatedMeasureQuery(Guid Id) : IQuery<CalculatedMeasureDto>;
