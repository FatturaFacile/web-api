// <copyright file="NoticeDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A notice to create: the reminder of the proposal or the messa in mora.</summary>
/// <param name="Customer">The customer.</param>
/// <param name="Kind">The kind, one of the notice kinds.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Level">The dunning level.</param>
/// <param name="Lines">The open items the notice concerns.</param>
/// <param name="Fee">The fee.</param>
/// <param name="IssuedOn">The date of issue.</param>
/// <param name="NewDueDate">The new due date the notice grants.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Locale">The language, already resolved.</param>
/// <param name="TemplateCode">The code of the text.</param>
/// <param name="PostCharges">Whether the interest and the fee are posted to the customer ledger.</param>
public sealed record NoticeDraft(
    Contact Customer,
    string Kind,
    string Jurisdiction,
    string Currency,
    int Level,
    IReadOnlyList<NoticeLineDraft> Lines,
    decimal Fee,
    DateOnly IssuedOn,
    DateOnly NewDueDate,
    string Channel,
    string Locale,
    string TemplateCode,
    bool PostCharges);
