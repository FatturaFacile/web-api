// <copyright file="ExportShortTimeClaimQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Downloads a short-time work claim as a CSV file with one row for every employee.</summary>
/// <param name="Id">The claim.</param>
public sealed record ExportShortTimeClaimQuery(Guid Id) : IQuery<PayrollDownloadFile>;
