// <copyright file="GetIntrastatCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Reads the code lists of the INTRASTAT forms.</summary>
public sealed record GetIntrastatCodesQuery : IRequest<IntrastatCodesDto>;
