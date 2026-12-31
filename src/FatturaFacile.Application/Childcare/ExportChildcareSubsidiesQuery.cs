// <copyright file="ExportChildcareSubsidiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Exports the subsidies of a month as CSV, one line per child.</summary>
/// <param name="Period">The month, yyyy-MM.</param>
/// <param name="Canton">Only this canton.</param>
public sealed record ExportChildcareSubsidiesQuery(string? Period, string? Canton) : IRequest<ChildcareFileDto>;
