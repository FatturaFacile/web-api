// <copyright file="GetDsarRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Gets a data subject request ("GET /api/v1/privacy/dsar/{id}").
/// </summary>
/// <param name="Id">The request identifier.</param>
public sealed record GetDsarRequestQuery(Guid Id) : IQuery<DsarRequestDto>;
