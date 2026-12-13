// <copyright file="GetMandatePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Prints a mandate in the language of the request.</summary>
/// <param name="Id">The mandate.</param>
public sealed record GetMandatePdfQuery(Guid Id) : IQuery<ScanFile>;
