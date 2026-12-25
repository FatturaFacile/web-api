// <copyright file="RecipientF24Lines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The F24 lines a settlement feeds; only Italian regimes pay through the F24.</summary>
public static class RecipientF24Lines
{
    /// <summary>Builds the lines.</summary>
    /// <param name="regime">The regime.</param>
    /// <param name="result">The calculation.</param>
    /// <param name="paymentDate">The payment date.</param>
    /// <param name="taxYear">The tax year.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<RecipientF24LineDto> Build(string regime, CompensationResult result, DateOnly paymentDate, int taxYear)
    {
        ArgumentNullException.ThrowIfNull(regime);
        ArgumentNullException.ThrowIfNull(result);
        var lines = new List<RecipientF24LineDto>();
        if (!string.Equals(RecipientRegimes.Jurisdiction(regime), RecipientJurisdictions.Italy, StringComparison.Ordinal))
        {
            return lines;
        }

        var month = paymentDate.Month.ToString("00", CultureInfo.InvariantCulture);
        if (result.Withholding > 0m)
        {
            var code = string.Equals(regime, RecipientRegimes.Agent25Bis, StringComparison.Ordinal) ? Parameters.F24AgentCode : Parameters.F24SelfEmployedCode;
            lines.Add(new RecipientF24LineDto(code, month, taxYear, result.Withholding, TaxF24Sections.Erario));
        }

        if (result.InpsTotal > 0m)
        {
            lines.Add(new RecipientF24LineDto(Parameters.F24InpsCode, month, taxYear, result.InpsTotal, TaxF24Sections.Inps));
        }

        return lines;
    }
}
