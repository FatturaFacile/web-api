// <copyright file="ListSddReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Lists the direct debits that came back, the latest first.</summary>
public sealed record ListSddReturnsQuery : IQuery<IReadOnlyList<SddReturnEventDto>>;
