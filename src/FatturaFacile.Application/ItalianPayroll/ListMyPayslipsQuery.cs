// <copyright file="ListMyPayslipsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Lists the payslips handed to the employee of the caller, the newest month first.</summary>
public sealed record ListMyPayslipsQuery : IQuery<IReadOnlyList<MyPayslipDto>>;
