// <copyright file="GetAdrInstructionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Handles <see cref="GetAdrInstructionsQuery"/>: the instructions in writing of ADR 5.4.3 for the load of one delivery note.</summary>
/// <param name="service">The delivery note rules.</param>
/// <param name="drivers">The driver certificates.</param>
/// <param name="vehicles">The vehicles.</param>
/// <param name="texts">The translated texts.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetAdrInstructionsQueryHandler(
    DeliveryNoteAdrService service,
    IRepository<AdrDriverCertificate> drivers,
    IRepository<AdrVehicleProfile> vehicles,
    DangerousGoodsTexts texts,
    ITabularPdfRenderer renderer)
    : IRequestHandler<GetAdrInstructionsQuery, SafetySheetFile>
{
    private const int Actions = 11;

    private const int EquipmentItems = 8;

    /// <inheritdoc/>
    public Task<SafetySheetFile> Handle(GetAdrInstructionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetySheetFile> HandleCoreAsync(GetAdrInstructionsQuery request, CancellationToken cancellationToken)
    {
        var note = await service.FindAsync(request.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        var summary = await service.FindSummaryAsync(note.Id, cancellationToken).ConfigureAwait(false);
        var result = await service.EvaluateAsync(note, summary, request.Language, cancellationToken).ConfigureAwait(false);
        if (!result.HasDangerousGoods)
        {
            throw DangerousGoodsErrors.Rule("dg_no_dangerous_goods");
        }

        Task<string> T(string key) => texts.TextAsync(result.Language, "ADR." + key, values: null, cancellationToken);
        IReadOnlyList<string> headers =
        [
            await T("PRINT.COL_DESCRIPTION").ConfigureAwait(false),
            await T("PRINT.COL_NET_QUANTITY").ConfigureAwait(false),
        ];
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            .. result.Lines.Select(l => (IReadOnlyList<string>)[l.OfficialDescription, l.NetQuantity.ToString("0.###", CultureInfo.InvariantCulture) + " " + l.QuantityBasis]),
        ];

        var footer = new List<string>(await CrewAsync(note, summary, T, cancellationToken).ConfigureAwait(false));
        footer.AddRange([string.Empty, await T("INSTR.ACTIONS_TITLE").ConfigureAwait(false), await T("INSTR.ACTIONS_INTRO").ConfigureAwait(false)]);
        for (var step = 1; step <= Actions; step++)
        {
            footer.Add(string.Create(CultureInfo.InvariantCulture, $"{step}. ") + await T(string.Create(CultureInfo.InvariantCulture, $"INSTR.ACTION_{step}")).ConfigureAwait(false));
        }

        footer.AddRange([string.Empty, await T("INSTR.CLASSES_TITLE").ConfigureAwait(false)]);
        foreach (var hazardClass in result.Lines.Select(l => l.HazardClass.Split('.')[0]).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            footer.Add(hazardClass + ": " + await T("INSTR.CLASS_" + hazardClass).ConfigureAwait(false));
        }

        footer.AddRange([string.Empty, await T("INSTR.EQUIPMENT_TITLE").ConfigureAwait(false)]);
        for (var item = 1; item <= EquipmentItems; item++)
        {
            footer.Add("- " + await T(string.Create(CultureInfo.InvariantCulture, $"INSTR.EQUIPMENT_{item}")).ConfigureAwait(false));
        }

        footer.Add(string.Empty);
        footer.AddRange(result.Statements);

        var title = await T("INSTR.TITLE").ConfigureAwait(false);
        var subtitle = "ADR 5.4.3 - " + note.DdtNumber + " - " + await T("INSTR.LOAD").ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(new TabularPdfDocument(title, subtitle, headers, rows, footer), firstPage: 1, cancellationToken).ConfigureAwait(false);
        var name = "adr-instructions-" + SafetySheetFileStorage.Sanitize(note.DdtNumber.Replace('/', '_')) + ".pdf";
        return new SafetySheetFile(name, "application/pdf", pdf);
    }

    private async Task<IReadOnlyList<string>> CrewAsync(DeliveryNote note, DeliveryNoteAdrSummary? summary, Func<string, Task<string>> text, CancellationToken cancellationToken)
    {
        var driver = summary?.DriverCertificateId is { } driverId ? await drivers.GetByIdAsync(driverId, cancellationToken).ConfigureAwait(false) : null;
        var vehicle = summary?.VehicleProfileId is { } vehicleId ? await vehicles.GetByIdAsync(vehicleId, cancellationToken).ConfigureAwait(false) : null;
        var crew = driver is null
            ? string.Empty
            : driver.DriverName + " (" + driver.CfpAdrNumber + " - " + driver.CfpAdrExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ")";

        return
        [
            string.Empty,
            await text("INSTR.CREW").ConfigureAwait(false),
            await text("INSTR.DRIVER").ConfigureAwait(false) + ": " + crew,
            await text("INSTR.VEHICLE").ConfigureAwait(false) + ": " + (vehicle?.LicensePlate ?? note.CarrierLicensePlate),
        ];
    }
}
