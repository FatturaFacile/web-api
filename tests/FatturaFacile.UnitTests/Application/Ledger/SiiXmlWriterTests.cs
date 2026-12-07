// <copyright file="SiiXmlWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SiiXmlWriterTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    [Fact]
    public void Write_WritesTheIssuedBookWithTheHolderAndARecordPerLine()
    {
        var file = SiiXmlWriter.Write(SiiTypes.Issued, Register(21m), "Acme <SL>", "B12345678", March, EndOfMarch);
        var root = XDocument.Parse(System.Text.Encoding.UTF8.GetString(file.Content.Span)).Root!;
        var record = root.Element("RegistroLRFacturasEmitidas")!;
        var detail = record.Element("DesgloseIVA")!.Element("DetalleIVA")!;

        Assert.Equal(("application/xml", "sii-issued-2026-03-01-2026-03-31.xml"), (file.ContentType, file.FileName));
        Assert.Equal(0x3C, file.Content.Span[0]);
        Assert.Equal("SuministroLRFacturasEmitidas", root.Name.LocalName);
        Assert.Equal(("1.1", "A0"), (root.Element("Cabecera")!.Element("IDVersionSii")!.Value, root.Element("Cabecera")!.Element("TipoComunicacion")!.Value));
        Assert.Equal(("Acme <SL>", "B12345678"), (root.Element("Cabecera")!.Element("Titular")!.Element("NombreRazon")!.Value, root.Element("Cabecera")!.Element("Titular")!.Element("NIF")!.Value));
        Assert.Equal(("2026", "03"), (record.Element("PeriodoLiquidacion")!.Element("Ejercicio")!.Value, record.Element("PeriodoLiquidacion")!.Element("Periodo")!.Value));
        Assert.Equal(("JE-1", "10-03-2026"), (record.Element("IDFactura")!.Element("NumSerieFactura")!.Value, record.Element("IDFactura")!.Element("FechaExpedicionFactura")!.Value));
        Assert.Equal("Sale", record.Element("DescripcionOperacion")!.Value);
        Assert.Equal(("21.00", "1000.00", "210.00"), (detail.Element("TipoImpositivo")!.Value, detail.Element("BaseImponible")!.Value, detail.Element("CuotaRepercutida")!.Value));
    }

    [Fact]
    public void Write_WritesTheReceivedBookWithTheDeductibleTaxAndAZeroRateForALineWithoutOne()
    {
        var file = SiiXmlWriter.Write(SiiTypes.Received, Register(null), string.Empty, string.Empty, March, EndOfMarch);
        var root = XDocument.Parse(System.Text.Encoding.UTF8.GetString(file.Content.Span)).Root!;
        var detail = root.Element("RegistroLRFacturasRecibidas")!.Element("DesgloseIVA")!.Element("DetalleIVA")!;

        Assert.Equal("SuministroLRFacturasRecibidas", root.Name.LocalName);
        Assert.Equal("sii-received-2026-03-01-2026-03-31.xml", file.FileName);
        Assert.Equal(("0.00", "210.00"), (detail.Element("TipoImpositivo")!.Value, detail.Element("CuotaSoportada")!.Value));
        Assert.Null(detail.Element("CuotaRepercutida"));
    }

    [Fact]
    public void Write_OfAnEmptyRegisterWritesTheHeaderOnly()
    {
        var file = SiiXmlWriter.Write(SiiTypes.Issued, new VatRegisterDto([], new VatRegisterTotalsDto(0, 0m, 0m)), "Acme", "B1", March, EndOfMarch);
        var root = XDocument.Parse(System.Text.Encoding.UTF8.GetString(file.Content.Span)).Root!;

        Assert.Single(root.Elements());
    }

    [Fact]
    public void Write_RejectsNullArguments()
    {
        var register = Register(21m);

        Assert.Throws<ArgumentNullException>(() => SiiXmlWriter.Write(null!, register, "A", "B", March, EndOfMarch));
        Assert.Throws<ArgumentNullException>(() => SiiXmlWriter.Write(SiiTypes.Issued, null!, "A", "B", March, EndOfMarch));
        Assert.Throws<ArgumentNullException>(() => SiiXmlWriter.Write(SiiTypes.Issued, register, null!, "B", March, EndOfMarch));
        Assert.Throws<ArgumentNullException>(() => SiiXmlWriter.Write(SiiTypes.Issued, register, "A", null!, March, EndOfMarch));
    }

    private static VatRegisterDto Register(decimal? rate)
    {
        var line = new VatRegisterLineDto(Guid.NewGuid(), "2026-03-10", "JE-1", 1, Guid.NewGuid(), "2200", "Sale", null, rate, "standard", 1000m, 210m);
        return new VatRegisterDto([line], new VatRegisterTotalsDto(1, 1000m, 210m));
    }
}
