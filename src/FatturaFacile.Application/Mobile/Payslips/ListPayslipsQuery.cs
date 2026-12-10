// <copyright file="ListPayslipsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Lists the published documents of the signed-in employee, the newest period first (Laravel "MobilePayslipController@index").
/// </summary>
/// <param name="Type">Only the documents of this kind.</param>
/// <param name="Year">Only the documents of this year.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 50 by default and 200 at most.</param>
public sealed record ListPayslipsQuery(string? Type, int? Year, int Page = 1, int PerPage = ListPayslipsQuery.DefaultPerPage) : IQuery<PayslipPage>
{
    /// <summary>The default page size (Laravel "paginate(50)").</summary>
    public const int DefaultPerPage = 50;
}
