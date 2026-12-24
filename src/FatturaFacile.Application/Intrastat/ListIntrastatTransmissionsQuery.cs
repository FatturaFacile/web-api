// <copyright file="ListIntrastatTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Lists the transmission attempts of a declaration, the latest first.</summary>
/// <param name="DeclarationId">The declaration.</param>
public sealed record ListIntrastatTransmissionsQuery(Guid DeclarationId) : IRequest<IReadOnlyList<IntrastatTransmissionDto>>;
