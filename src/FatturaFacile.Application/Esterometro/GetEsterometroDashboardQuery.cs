// <copyright file="GetEsterometroDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Reads the dashboard of the self-invoices of the company.</summary>
public sealed record GetEsterometroDashboardQuery : IQuery<EsterometroDashboardDto>;
