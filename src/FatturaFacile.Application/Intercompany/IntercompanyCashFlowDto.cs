// <copyright file="IntercompanyCashFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The consolidated cash flow statement of a run, by the indirect method.
/// </summary>
public sealed record IntercompanyCashFlowDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the run of the opening balances, if any.</summary>
    public Guid? OpeningRunId { get; init; }

    /// <summary>Gets a value indicating whether there are opening balances.</summary>
    public bool OpeningAvailable { get; init; }

    /// <summary>Gets the operating cash flow.</summary>
    public string Operating { get; init; } = string.Empty;

    /// <summary>Gets the investing cash flow.</summary>
    public string Investing { get; init; } = string.Empty;

    /// <summary>Gets the financing cash flow.</summary>
    public string Financing { get; init; } = string.Empty;

    /// <summary>Gets the effect of the translation.</summary>
    public string FxEffect { get; init; } = string.Empty;

    /// <summary>Gets the change explained by the sections.</summary>
    public string NetChange { get; init; } = string.Empty;

    /// <summary>Gets the opening cash.</summary>
    public string OpeningCash { get; init; } = string.Empty;

    /// <summary>Gets the closing cash.</summary>
    public string ClosingCash { get; init; } = string.Empty;

    /// <summary>Gets the change of cash the classification does not explain.</summary>
    public string Unreconciled { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IntercompanyCashFlowLineDto> Lines { get; init; } = [];

    /// <summary>Gets the accounts without a reporting class.</summary>
    public IReadOnlyList<string> UnclassifiedAccounts { get; init; } = [];
}
