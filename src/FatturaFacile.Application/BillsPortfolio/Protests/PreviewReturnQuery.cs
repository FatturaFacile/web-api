// <copyright file="PreviewReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Computes what a return would do without changing anything.</summary>
/// <param name="Return">The return.</param>
public sealed record PreviewReturnQuery(RegisterReturnCommand Return) : IQuery<ReturnPreviewDto>;
