// <copyright file="CalculateVcardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Builds the vCard of a business card; nothing is stored.</summary>
/// <param name="Input">The card.</param>
public sealed record CalculateVcardQuery(VcardInput Input) : IRequest<VcardDto>;
