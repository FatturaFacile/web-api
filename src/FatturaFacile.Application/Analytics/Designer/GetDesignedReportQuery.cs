// <copyright file="GetDesignedReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>A designed report.</summary>
/// <param name="Id">The report.</param>
public sealed record GetDesignedReportQuery(Guid Id) : IQuery<DesignedReportDto>;
