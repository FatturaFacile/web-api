// <copyright file="GetRtiBillingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One billing.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiBillingQuery(Guid Id) : IQuery<RtiBillingDto>;
