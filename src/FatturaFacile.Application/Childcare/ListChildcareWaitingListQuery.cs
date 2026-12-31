// <copyright file="ListChildcareWaitingListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the children waiting for a place.</summary>
public sealed record ListChildcareWaitingListQuery : IRequest<IReadOnlyList<ChildcareChildDto>>;
