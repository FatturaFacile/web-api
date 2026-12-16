// <copyright file="PreviewLeaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The measurement a draft would get on activation, without saving anything.</summary>
/// <param name="Id">The lease.</param>
public sealed record PreviewLeaseQuery(Guid Id) : IQuery<LeasePreviewDto>;
