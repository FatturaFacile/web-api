// <copyright file="PosOrderInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates the cart shared by checkout, parking and the offline batch.</summary>
public sealed class PosOrderInputValidator : AbstractValidator<PosOrderInput>
{
    private const int MaxLines = 500;
    private const int MaxPayments = 12;

    /// <summary>Initializes a new instance of the <see cref="PosOrderInputValidator"/> class for a checkout.</summary>
    public PosOrderInputValidator()
        : this(paymentsRequired: true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PosOrderInputValidator"/> class.</summary>
    /// <param name="paymentsRequired">Whether the cart must carry its payments.</param>
    public PosOrderInputValidator(bool paymentsRequired)
    {
        _ = RuleFor(o => o.ClientOfflineUuid).NotEmpty().OverridePropertyName("client_offline_uuid");
        _ = RuleFor(o => o.PosSessionId).NotEmpty().OverridePropertyName("pos_session_id");
        _ = RuleFor(o => o.DocumentType).Must(t => t is null || PosDocumentTypes.All.Contains(t, StringComparer.Ordinal)).OverridePropertyName("document_type");
        _ = RuleFor(o => o.Note).MaximumLength(500).OverridePropertyName("note");
        _ = RuleFor(o => o.TableLabel).MaximumLength(80).OverridePropertyName("table_label");
        _ = RuleFor(o => o.Lines).NotEmpty().Must(l => l is null || l.Count <= MaxLines).OverridePropertyName("lines");
        _ = RuleForEach(o => o.Lines).SetValidator(new PosOrderLineInputValidator()).OverridePropertyName("lines");
        _ = RuleFor(o => o.Payments).NotNull().When(_ => paymentsRequired).OverridePropertyName("payments");
        _ = RuleFor(o => o.Payments).Must(p => p is null || p.Count <= MaxPayments).OverridePropertyName("payments");
        _ = RuleForEach(o => o.Payments).SetValidator(new PosPaymentInputValidator()).OverridePropertyName("payments");
    }
}
