// <copyright file="PagoPaFlowData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>What a flow of the settlement (FdR) says, whatever its format.</summary>
/// <param name="FlowId">The identifier of the flow.</param>
/// <param name="Iur">The unique regulation identifier.</param>
/// <param name="FlowDate">The date of the flow; <see langword="null"/> when the flow does not say.</param>
/// <param name="PspId">The payment service provider.</param>
/// <param name="PspName">The name of the payment service provider.</param>
/// <param name="RegulationDate">The date the money moved.</param>
/// <param name="TotalPaymentsCount">The number of payments the flow states; <see langword="null"/> when it does not say.</param>
/// <param name="TotalAmountCents">The total the flow states, in cents; <see langword="null"/> when it does not say.</param>
/// <param name="Lines">The payment lines.</param>
public sealed record PagoPaFlowData(
    string FlowId,
    string Iur,
    DateOnly? FlowDate,
    string? PspId,
    string? PspName,
    DateOnly? RegulationDate,
    int? TotalPaymentsCount,
    long? TotalAmountCents,
    IReadOnlyList<PagoPaFlowLine> Lines);
