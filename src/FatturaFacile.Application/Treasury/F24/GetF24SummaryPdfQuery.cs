// <copyright file="GetF24SummaryPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Renders the printable summary of a delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record GetF24SummaryPdfQuery(Guid Id) : IQuery<F24FileDto>;
