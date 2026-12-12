// <copyright file="PaymentFlowDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>
/// An outgoing payment file flow (Laravel "PaymentFlow"): Swiss pain.001.001.09 or .03, SEPA pain.001.001.03 and CBI.
/// </summary>
/// <param name="Flow">The key of the flow.</param>
/// <param name="PainVersion">The pain.001.001 version ("03" or "09").</param>
/// <param name="IsSwiss">Whether it is a Swiss flow.</param>
/// <param name="RequiresCuc">Whether the CUC of the company is needed.</param>
public sealed record PaymentFlowDefinition(string Flow, string PainVersion, bool IsSwiss, bool RequiresCuc)
{
    /// <summary>The Swiss pain.001.001.09 flow.</summary>
    public const string ChPain001V09 = "ch_pain001_09";

    /// <summary>The Swiss pain.001.001.03 flow.</summary>
    public const string ChPain001V03 = "ch_pain001_03";

    /// <summary>The SEPA pain.001.001.03 flow.</summary>
    public const string SepaPain001V03 = "sepa_pain001_03";

    /// <summary>The CBI flow.</summary>
    public const string CbiSepaV03 = "cbi_sepa_03";

    /// <summary>Gets the flows.</summary>
    public static IReadOnlyList<PaymentFlowDefinition> All { get; } =
    [
        new(ChPain001V09, "09", IsSwiss: true, RequiresCuc: false),
        new(ChPain001V03, "03", IsSwiss: true, RequiresCuc: false),
        new(SepaPain001V03, "03", IsSwiss: false, RequiresCuc: false),
        new(CbiSepaV03, "03", IsSwiss: false, RequiresCuc: true),
    ];

    /// <summary>Gets the currencies the flow accepts.</summary>
    public IReadOnlyList<string> Currencies => IsSwiss ? ["CHF", "EUR"] : ["EUR"];

    /// <summary>Gets the file format of a batch of the flow.</summary>
    public string BatchFormat => IsSwiss ? PaymentProposalFormats.IsoPain001Ch : PaymentProposalFormats.SepaPain001It;

    /// <summary>Gets the payment method of a batch of the flow.</summary>
    public string PaymentMethod => IsSwiss ? PaymentBatchMethods.SwissQrPain001 : PaymentBatchMethods.SepaCreditTransfer;

    /// <summary>Finds a flow.</summary>
    /// <param name="flow">The key.</param>
    /// <returns>The flow, or <see langword="null"/>.</returns>
    public static PaymentFlowDefinition? Find(string? flow) => All.FirstOrDefault(f => string.Equals(f.Flow, flow, StringComparison.Ordinal));
}
