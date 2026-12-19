// <copyright file="ExportJointCommissionReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the report for the joint commission of a construction agreement as a CSV file.</summary>
/// <param name="Fields">The query string.</param>
public sealed record ExportJointCommissionReportQuery(ConstructionReportFields Fields) : IQuery<PayrollDownloadFile>, IConstructionReportRequest;
