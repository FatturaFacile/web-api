// <copyright file="SupplierProfileDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The profile part of the master data.</summary>
/// <param name="CountryCode">CountryCode.</param>
/// <param name="LegalName">LegalName.</param>
/// <param name="TradeName">TradeName.</param>
/// <param name="SupplierType">SupplierType.</param>
/// <param name="DefaultPaymentMethod">DefaultPaymentMethod.</param>
/// <param name="MinimumOrderValue">MinimumOrderValue.</param>
/// <param name="LeadTimeDays">LeadTimeDays.</param>
/// <param name="FrameworkContractId">FrameworkContractId.</param>
/// <param name="PriceListId">PriceListId.</param>
/// <param name="UidNumber">UidNumber.</param>
/// <param name="UidVatSuffix">UidVatSuffix.</param>
/// <param name="ChVatLiable">ChVatLiable.</param>
/// <param name="ChVatRate">ChVatRate.</param>
/// <param name="AvsStatus">AvsStatus.</param>
/// <param name="SuvaNumber">SuvaNumber.</param>
/// <param name="SuvaStatus">SuvaStatus.</param>
/// <param name="LegalForm">LegalForm.</param>
/// <param name="LegalSeat">LegalSeat.</param>
/// <param name="Iban">Iban.</param>
/// <param name="IsQrIban">IsQrIban.</param>
/// <param name="QrReferenceType">QrReferenceType.</param>
/// <param name="Bic">Bic.</param>
/// <param name="ClearingNumber">ClearingNumber.</param>
/// <param name="PartitaIva">PartitaIva.</param>
/// <param name="CodiceFiscale">CodiceFiscale.</param>
/// <param name="SdiCode">SdiCode.</param>
/// <param name="PecEmail">PecEmail.</param>
/// <param name="RegimeFiscale">RegimeFiscale.</param>
/// <param name="SplitPayment">SplitPayment.</param>
/// <param name="WithholdingEnabled">WithholdingEnabled.</param>
/// <param name="WithholdingRate">WithholdingRate.</param>
/// <param name="WithholdingTaxableBasePercent">WithholdingTaxableBasePercent.</param>
/// <param name="WithholdingReasonCode">WithholdingReasonCode.</param>
/// <param name="PensionFundEnabled">PensionFundEnabled.</param>
/// <param name="PensionFundType">PensionFundType.</param>
/// <param name="PensionFundRate">PensionFundRate.</param>
/// <param name="VirtualStampDuty">VirtualStampDuty.</param>
/// <param name="ZefixVerifiedAt">ZefixVerifiedAt.</param>
/// <param name="ViesVerifiedAt">ViesVerifiedAt.</param>
public sealed record SupplierProfileDetails(
    string CountryCode,
    string LegalName,
    string? TradeName,
    string SupplierType,
    string? DefaultPaymentMethod,
    decimal? MinimumOrderValue,
    int? LeadTimeDays,
    Guid? FrameworkContractId,
    Guid? PriceListId,
    string? UidNumber,
    string? UidVatSuffix,
    bool ChVatLiable,
    decimal? ChVatRate,
    string? AvsStatus,
    string? SuvaNumber,
    string? SuvaStatus,
    string? LegalForm,
    string? LegalSeat,
    string? Iban,
    bool IsQrIban,
    string? QrReferenceType,
    string? Bic,
    string? ClearingNumber,
    string? PartitaIva,
    string? CodiceFiscale,
    string? SdiCode,
    string? PecEmail,
    string? RegimeFiscale,
    bool SplitPayment,
    bool WithholdingEnabled,
    decimal? WithholdingRate,
    decimal? WithholdingTaxableBasePercent,
    string? WithholdingReasonCode,
    bool PensionFundEnabled,
    string? PensionFundType,
    decimal? PensionFundRate,
    bool VirtualStampDuty,
    DateTime? ZefixVerifiedAt,
    DateTime? ViesVerifiedAt)
{
    /// <summary>Maps a profile.</summary>
    /// <param name="p">The entity.</param>
    /// <returns>The details.</returns>
    public static SupplierProfileDetails From(SupplierMasterProfile p)
    {
        ArgumentNullException.ThrowIfNull(p);
        return new SupplierProfileDetails(
            p.CountryCode,
            p.LegalName,
            p.TradeName,
            p.SupplierType,
            p.DefaultPaymentMethod,
            p.MinimumOrderValue,
            p.LeadTimeDays,
            p.FrameworkContractId,
            p.PriceListId,
            p.UidNumber,
            p.UidVatSuffix,
            p.ChVatLiable,
            p.ChVatRate,
            p.AvsStatus,
            p.SuvaNumber,
            p.SuvaStatus,
            p.LegalForm,
            p.LegalSeat,
            p.Iban,
            p.IsQrIban,
            p.QrReferenceType,
            p.Bic,
            p.ClearingNumber,
            p.PartitaIva,
            p.CodiceFiscale,
            p.SdiCode,
            p.PecEmail,
            p.RegimeFiscale,
            p.SplitPayment,
            p.WithholdingEnabled,
            p.WithholdingRate,
            p.WithholdingTaxableBasePercent,
            p.WithholdingReasonCode,
            p.PensionFundEnabled,
            p.PensionFundType,
            p.PensionFundRate,
            p.VirtualStampDuty,
            p.ZefixVerifiedAt,
            p.ViesVerifiedAt);
    }
}
