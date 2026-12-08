// <copyright file="ItalianVatRegisterEntriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatRegisterEntriesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_AssignsProgressiveProtocolsAndReplaysTheIdempotencyKey()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IveStore");
        var section = await world.Client.SectionIdAsync("VEN");
        using var first = new HttpRequestMessage(HttpMethod.Post, EntriesRoot) { Content = JsonContent.Create(EntryBody(section)) };
        first.Headers.Add("Idempotency-Key", "iv-entry-1");
        using var second = new HttpRequestMessage(HttpMethod.Post, EntriesRoot) { Content = JsonContent.Create(EntryBody(section)) };
        second.Headers.Add("Idempotency-Key", "iv-entry-1");

        using var created = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);
        var next = await world.Client.RecordEntryAsync(section);

        var json = await created.ReadJsonAsync();
        var data = json.GetProperty("data");
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replay.StatusCode));
        Assert.Equal("Entry registered", json.GetProperty("message").GetString());
        Assert.Equal(data.Id(), (await replay.DataAsync()).Id());
        Assert.Equal((1, 2), (data.GetProperty("protocol_number").GetInt32(), next.GetProperty("protocol_number").GetInt32()));
        Assert.Equal(("2025-02-10", "ordinary", "100.00", "22.00", "22.00", "122.00"), (data.Text("entry_date"), data.Text("document_kind"), data.Text("taxable_amount"), data.Text("vat_rate"), data.Text("vat_amount"), data.Text("gross_amount")));
        Assert.Equal(("100.00", "0.00", "0.00", null), (data.Text("deduction_percentage"), data.Text("deductible_vat"), data.Text("non_deductible_vat"), data.Text("non_deductible_reason")));
        Assert.False(data.GetProperty("is_locked").GetBoolean());
    }

    [Fact]
    public async Task Store_SplitsThePurchaseVatAndNegatesCreditNotes()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvePurchase");
        var section = await world.Client.SectionIdAsync("ACQ-NC");

        var entry = await world.Client.CreateAsync(EntriesRoot, new { section_id = section, entry_date = "2025-02-01", taxable_amount = 200, vat_rate = 22, deduction_percentage = 40 });

        Assert.Equal(("credit_note", "-200.00", "-44.00", "-17.60", "-26.40", "other"), (entry.Text("document_kind"), entry.Text("taxable_amount"), entry.Text("vat_amount"), entry.Text("deductible_vat"), entry.Text("non_deductible_vat"), entry.Text("non_deductible_reason")));
    }

    [Fact]
    public async Task Store_RejectsInvalidDocumentsWith422()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IveInvalid");
        var section = await world.Client.SectionIdAsync("VEN");
        var goods = await world.Client.SectionIdAsync("MCT");

        using var empty = await world.Client.PostAsJsonAsync(EntriesRoot, new { });
        using var references = await world.Client.PostAsJsonAsync(EntriesRoot, new { section_id = Guid.CreateVersion7(), entry_date = "2025-02-01", taxable_amount = 1, contact_id = Guid.CreateVersion7(), branch_id = Guid.CreateVersion7() });
        using var types = await world.Client.PostAsJsonAsync(EntriesRoot, new { section_id = "x", entry_date = "10/02/2025", taxable_amount = "abc" });
        using var nature = await world.Client.PostAsJsonAsync(EntriesRoot, new { section_id = section, entry_date = "2025-02-01", taxable_amount = 100 });
        using var mismatch = await world.Client.PostAsJsonAsync(EntriesRoot, new { section_id = section, entry_date = "2025-02-01", taxable_amount = 100, vat_rate = 22, vat_amount = 30 });
        using var wrongRegister = await world.Client.PostAsJsonAsync(EntriesRoot, EntryBody(goods));

        Assert.All(new[] { empty, references, types, nature, mismatch, wrongRegister }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var referenceKeys = await UsTaxTestSupport.UsTaxErrorKeysAsync(references);
        Assert.Contains("section_id", referenceKeys);
        Assert.Contains("contact_id", referenceKeys);
        Assert.Contains("branch_id", referenceKeys);
        var typeKeys = await UsTaxTestSupport.UsTaxErrorKeysAsync(types);
        Assert.Contains("section_id", typeKeys);
        Assert.Contains("entry_date", typeKeys);
        Assert.Contains("taxable_amount", typeKeys);
        Assert.Equal("italian_vat_vat_nature_required", (await nature.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_vat_amount_mismatch", (await mismatch.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_section_is_goods_register", (await wrongRegister.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task Destroy_SoftDeletesAndNeverReusesTheProtocol()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IveDelete");
        var section = await world.Client.SectionIdAsync("VEN");
        var entry = await world.Client.RecordEntryAsync(section);

        using var deleted = await world.Client.DeleteAsync(new Uri($"{EntriesRoot}/{entry.Id()}", UriKind.Relative));
        using var again = await world.Client.DeleteAsync(new Uri($"{EntriesRoot}/{entry.Id()}", UriKind.Relative));
        var next = await world.Client.RecordEntryAsync(section);

        Assert.Equal((HttpStatusCode.NoContent, HttpStatusCode.NotFound), (deleted.StatusCode, again.StatusCode));
        Assert.Equal("italian_vat_entry_not_found", (await again.ReadJsonAsync()).Code());
        Assert.Equal(2, next.GetProperty("protocol_number").GetInt32());
    }

    [Fact]
    public async Task ReverseAndDestroy_RespectThePrintedPeriod()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IveReverse");
        var section = await world.Client.SectionIdAsync("VEN");
        var entry = await world.Client.RecordEntryAsync(section);
        _ = await world.Client.PrintAsync(section);
        var reverse = $"{EntriesRoot}/{entry.Id()}/reverse";

        using var locked = await world.Client.DeleteAsync(new Uri($"{EntriesRoot}/{entry.Id()}", UriKind.Relative));
        using var late = await world.Client.PostAsJsonAsync(EntriesRoot, EntryBody(section, "2025-03-31"));
        using var closed = await world.Client.PostAsJsonAsync(reverse, new { entry_date = "2025-03-01" });
        using var missingDate = await world.Client.PostAsJsonAsync(reverse, new { reason = new string('x', 201) });
        using var reversed = await world.Client.PostAsJsonAsync(reverse, new { entry_date = "2025-04-01" });

        Assert.All(new[] { locked, late, closed }, r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
        Assert.Equal("italian_vat_register_entry_locked", (await locked.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_period_locked", (await late.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingDate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reversed.StatusCode);
        var data = await reversed.DataAsync();
        Assert.Equal(("-100.00", "-22.00", "Reversal of protocol 1", "vat_register_entry"), (data.Text("taxable_amount"), data.Text("vat_amount"), data.Text("notes"), data.Text("source_type")));
        Assert.Equal((entry.Id(), 2), (data.Text("source_id"), data.GetProperty("protocol_number").GetInt32()));
    }

    [Fact]
    public async Task OtherTenants_CannotTouchTheLines()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IveOwner");
        using var other = await factory.SeedItalianVatWorldAsync("IveStranger");
        var section = await world.Client.SectionIdAsync("VEN");
        var entry = await world.Client.RecordEntryAsync(section);

        using var write = await other.Client.PostAsJsonAsync(EntriesRoot, EntryBody(section));
        using var delete = await other.Client.DeleteAsync(new Uri($"{EntriesRoot}/{entry.Id()}", UriKind.Relative));
        using var reverse = await other.Client.PostAsJsonAsync($"{EntriesRoot}/{entry.Id()}/reverse", new { entry_date = "2025-04-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, write.StatusCode);
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (delete.StatusCode, reverse.StatusCode));
    }
}
