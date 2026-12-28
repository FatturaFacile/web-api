// <copyright file="GetSiemDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Reads the security dashboard.</summary>
public sealed record GetSiemDashboardQuery : IRequest<SiemDashboardDto>;
