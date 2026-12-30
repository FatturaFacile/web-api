// <copyright file="ListDueCampaignsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the scheduled campaigns of every company whose time has come.</summary>
public sealed record ListDueCampaignsQuery : IRequest<IReadOnlyList<DueCampaign>>;
