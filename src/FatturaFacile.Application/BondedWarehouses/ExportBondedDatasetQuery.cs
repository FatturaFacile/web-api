// <copyright file="ExportBondedDatasetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Exports a register as CSV or PDF, with the filters of its list.
/// </summary>
/// <param name="Dataset">mrn-lots, cgu-ledger, vat-register or aeo-audits.</param>
/// <param name="Format">csv or pdf.</param>
/// <param name="Lots">The MRN lot filters.</param>
/// <param name="Ledger">The guarantee ledger filters.</param>
/// <param name="Register">The IVA register filters.</param>
/// <param name="Audits">The audit log filters.</param>
public sealed record ExportBondedDatasetQuery(
    string Dataset,
    string Format,
    ListMrnLotsQuery Lots,
    ListCguLedgerQuery Ledger,
    ListVatRegisterQuery Register,
    ListAeoAuditsQuery Audits) : IRequest<LedgerExportFile>;
