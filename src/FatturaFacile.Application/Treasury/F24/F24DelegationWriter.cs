// <copyright file="F24DelegationWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Writes the sent data on a delegation and builds its lines.</summary>
public static class F24DelegationWriter
{
    /// <summary>Writes the header and the totals, and builds the lines.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="input">The validated input.</param>
    /// <returns>The new lines, not yet stored.</returns>
    public static IReadOnlyList<F24DelegationLine> Apply(F24Delegation delegation, F24DelegationInput input)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(input);
        delegation.BankAccountId = input.BankAccountId.Value;
        delegation.HasComplianceVisto = input.HasComplianceVisto.Value ?? false;
        delegation.TaxpayerFiscalCode = input.TaxpayerFiscalCode.Value!.Trim().ToUpperInvariant();
        delegation.TaxpayerName = input.TaxpayerName.Value!.Trim();
        delegation.TaxpayerFirstName = input.TaxpayerFirstName.Value;
        delegation.TaxpayerBirthDate = input.TaxpayerBirthDate.Value;
        delegation.TaxpayerBirthPlace = input.TaxpayerBirthPlace.Value;
        delegation.TaxpayerBirthProvince = input.TaxpayerBirthProvince.Value?.ToUpperInvariant();
        delegation.TaxpayerGender = input.TaxpayerGender.Value?.ToUpperInvariant();
        delegation.PaymentDate = input.PaymentDate.Value!.Value;
        List<F24DelegationLine> lines = [.. input.Lines.Value!.Select((line, position) => Line(delegation.Id, line, position))];
        F24DelegationRules.ApplyTotals(delegation, lines);
        return lines;
    }

    private static F24DelegationLine Line(Guid delegationId, F24LineInput input, int position) => new()
    {
        F24DelegationId = delegationId,
        Position = position,
        Section = input.Section.Value!,
        TaxCode = input.TaxCode.Value!.ToUpperInvariant(),
        InstitutionCode = input.InstitutionCode.Value?.ToUpperInvariant(),
        ReferenceNumber = input.ReferenceNumber.Value,
        Installment = input.Installment.Value,
        ReferencePeriod = input.ReferencePeriod.Value,
        ReferencePeriodTo = input.ReferencePeriodTo.Value,
        ReferenceYear = input.ReferenceYear.Value,
        DebitAmount = Math.Round(input.DebitAmount.Value ?? 0m, 2, MidpointRounding.ToZero),
        CreditAmount = Math.Round(input.CreditAmount.Value ?? 0m, 2, MidpointRounding.ToZero),
        LineKind = input.LineKind.Value ?? F24LineKinds.Tax,
        SourceType = input.SourceType.Value,
        SourceId = input.SourceId.Value,
        Description = input.Description.Value,
        ImuFlags = input.ImuFlags is null ? null : JsonSerializer.Serialize(input.ImuFlags),
    };
}
