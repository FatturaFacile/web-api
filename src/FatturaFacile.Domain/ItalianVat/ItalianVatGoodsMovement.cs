// <copyright file="ItalianVatGoodsMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// One line of the register of third-party goods (Laravel "ThirdPartyGoodsMovement", table "it_third_party_goods_movements").
/// A printed movement is locked.
/// </summary>
public sealed class ItalianVatGoodsMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatGoodsMovement"/> class.
    /// </summary>
    /// <param name="protocol">The position of the movement.</param>
    /// <param name="details">The movement.</param>
    public ItalianVatGoodsMovement(ItalianVatProtocol protocol, ItalianVatGoodsDetails details)
    {
        ArgumentNullException.ThrowIfNull(protocol);
        ArgumentNullException.ThrowIfNull(details);
        if (protocol.Number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(protocol), protocol.Number, "The protocol number must be positive.");
        }

        SectionId = protocol.SectionId;
        ProtocolNumber = protocol.Number;
        MovementDate = protocol.EntryDate;
        Year = protocol.EntryDate.Year;
        MovementType = ItalianVatVocabulary.GoodsMovementTypes.Contains(details.MovementType, StringComparer.Ordinal)
            ? details.MovementType
            : throw new ArgumentException("The movement type is not supported.", nameof(details));
        ContactId = details.ContactId;
        Description = CatalogText.Required(details.Description, 200, nameof(details));
        Unit = CatalogText.Required(details.Unit, 10, nameof(details));
        Quantity = details.Quantity;
        Value = details.Value;
        DocumentNumber = details.DocumentNumber;
        DocumentDate = details.DocumentDate;
        Notes = details.Notes;
    }

    private ItalianVatGoodsMovement()
    {
        MovementType = string.Empty;
        Description = string.Empty;
        Unit = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the sectional.</summary>
    public Guid SectionId { get; }

    /// <summary>Gets the register year.</summary>
    public int Year { get; }

    /// <summary>Gets the progressive protocol number.</summary>
    public int ProtocolNumber { get; }

    /// <summary>Gets the definitive print that covers the movement.</summary>
    public Guid? PrintId { get; private set; }

    /// <summary>Gets the date of the movement.</summary>
    public DateOnly MovementDate { get; }

    /// <summary>Gets the movement type.</summary>
    public string MovementType { get; }

    /// <summary>Gets the owner of the goods.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the description.</summary>
    public string Description { get; }

    /// <summary>Gets the unit of measure.</summary>
    public string Unit { get; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; }

    /// <summary>Gets the value.</summary>
    public decimal Value { get; }

    /// <summary>Gets the number of the accompanying document.</summary>
    public string? DocumentNumber { get; }

    /// <summary>Gets the date of the accompanying document.</summary>
    public DateOnly? DocumentDate { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Locks the movement under a definitive print.
    /// </summary>
    /// <param name="printId">The print.</param>
    /// <exception cref="InvalidOperationException">The movement is already printed.</exception>
    public void AttachPrint(Guid printId) => PrintId = PrintId is null ? printId : throw new InvalidOperationException("A printed line cannot be changed.");
}
