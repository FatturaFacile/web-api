// <copyright file="GetVatActivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets a separate VAT activity.</summary>
/// <param name="Id">The activity.</param>
public sealed record GetVatActivityQuery(Guid Id) : IQuery<VatActivityDto>;
