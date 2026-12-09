// <copyright file="AiKnowledgeIndexTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiKnowledgeIndexTests
{
    [Fact]
    public void Chunks_CollapseWhiteSpaceAndSplitLongTexts()
    {
        Assert.Empty(VectorIndexService.Chunks(null));
        Assert.Empty(VectorIndexService.Chunks("  \r\n\t "));
        Assert.Equal("a b c", Assert.Single(VectorIndexService.Chunks(" a \n b\t c ")));

        var text = string.Join(' ', Enumerable.Repeat("word", 600));
        var chunks = VectorIndexService.Chunks(text);

        Assert.True(chunks.Count >= 3);
        Assert.All(chunks, chunk => Assert.True(chunk.Length <= VectorIndexService.ChunkChars));
        Assert.Equal(text.Replace(" ", string.Empty, StringComparison.Ordinal), string.Concat(chunks).Replace(" ", string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public void Chunks_NeverCutASurrogatePairInTwo()
    {
        var text = new string('a', VectorIndexService.ChunkChars - 1) + "😀" + new string('b', 100);

        var chunks = VectorIndexService.Chunks(text);

        Assert.Equal(2, chunks.Count);
        Assert.Equal(VectorIndexService.ChunkChars - 1, chunks[0].Length);
        Assert.StartsWith("😀", chunks[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Hash_IsALowerCaseSha256()
    {
        var hash = VectorIndexService.Hash("abc");

        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", hash);
        _ = Assert.Throws<ArgumentNullException>(() => VectorIndexService.Hash(null!));
    }

    [Fact]
    public async Task Source_ReadsTheContactsInvoicesQuotesAndTheFiscalRules()
    {
        var h = Populated(out var invoice, out var quote);

        var documents = await h.Source.LoadAsync(default);

        Assert.Equal(3 + KnowledgeRules.All.Count, documents.Count);
        var contact = documents.Single(d => string.Equals(d.Type, "contact", StringComparison.Ordinal));
        Assert.Contains("Rossi SA", contact.Text, StringComparison.Ordinal);
        Assert.Equal("/contacts/" + contact.Id, contact.Route);
        var bill = documents.Single(d => string.Equals(d.Type, "invoice", StringComparison.Ordinal));
        Assert.Equal(invoice.Id.ToString("D"), bill.Id);
        Assert.Equal("Invoice INV-77 of 2026-06-15, due 2026-07-15, total 250.50 CHF, status unpaid. Pay by transfer", bill.Text);
        var offer = documents.Single(d => string.Equals(d.Type, "quote", StringComparison.Ordinal));
        Assert.Equal("Quote Q-1 of 2026-06-15, total 0.00 CHF, status draft.", offer.Text);
        Assert.Equal("/quotes/" + quote.Id.ToString("D"), offer.Route);
        Assert.Equal(KnowledgeRules.All.Count, documents.Count(d => string.Equals(d.Type, KnowledgeRules.SourceType, StringComparison.Ordinal)));
        Assert.All(documents.Where(d => string.Equals(d.Type, KnowledgeRules.SourceType, StringComparison.Ordinal)), d => Assert.Null(d.Route));
    }

    [Fact]
    public async Task Source_WritesAMissingDueDateAsNothing()
    {
        var h = new AiCopilotHarness();
        _ = h.AddInvoice(h.Base.AddContact(company: "Rossi SA"), "INV-1", 10m);

        var documents = await h.Source.LoadAsync(default);

        Assert.Contains("due ,", documents.Single(d => string.Equals(d.Type, "invoice", StringComparison.Ordinal)).Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Rebuild_EmbedsEveryDocumentThenReusesTheUnchangedOnes()
    {
        var h = Populated(out var invoice, out _);
        var total = 3 + KnowledgeRules.All.Count;

        var first = await h.Index.RebuildAsync(default);
        var second = await h.Index.RebuildAsync(default);
        invoice.SetNotes("Pay by cheque");
        var third = await h.Index.RebuildAsync(default);

        Assert.Equal(new IndexRebuildResult(total, 0, 0), first);
        Assert.Equal(new IndexRebuildResult(0, total, 0), second);
        Assert.Equal(new IndexRebuildResult(1, total - 1, 0), third);
        Assert.Equal(total, h.Embeddings.Items.Count);
        Assert.All(h.Embeddings.Items, e =>
        {
            Assert.Equal(LocalHashEmbedder.Dimensions, e.Dimension);
            Assert.Equal(LocalHashEmbedder.ModelName, e.Model);
            Assert.Equal(AiEmbedding.HashLength, e.ContentHash.Length);
        });
        var stored = h.Embeddings.Items.Single(e => string.Equals(e.SourceType, "invoice", StringComparison.Ordinal));
        Assert.Contains("Pay by cheque", stored.Content, StringComparison.Ordinal);
        Assert.Equal("/invoices/" + invoice.Id.ToString("D"), JsonElement.Parse(stored.MetadataJson!).GetProperty("route").GetString());
        Assert.Null(h.Embeddings.Items.Single(e => string.Equals(e.SourceId, "ch_qr_bill", StringComparison.Ordinal)).MetadataJson);
    }

    [Fact]
    public async Task Rebuild_RemovesTheChunksOfDeletedSourcesAndReEmbedsAnotherModel()
    {
        var h = Populated(out _, out _);
        _ = await h.Index.RebuildAsync(default);
        h.Base.Contacts.Items.Clear();
        foreach (var embedding in h.Embeddings.Items)
        {
            embedding.Model = "older-model";
        }

        var result = await h.Index.RebuildAsync(default);

        Assert.Equal(1, result.Removed);
        Assert.Equal(2 + KnowledgeRules.All.Count, result.Indexed);
        Assert.Equal(0, result.Reused);
        Assert.DoesNotContain(h.Embeddings.Items, e => string.Equals(e.SourceType, "contact", StringComparison.Ordinal));
        Assert.All(h.Embeddings.Items, e => Assert.Equal(LocalHashEmbedder.ModelName, e.Model));
    }

    [Fact]
    public async Task Rebuild_SplitsALongDocumentIntoNumberedChunksAndSavesInBatches()
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Rossi SA");
        _ = h.AddInvoice(contact, "INV-LONG", 10m, configure: i => i.SetNotes(string.Join(' ', Enumerable.Repeat("remark", 400))));
        for (var i = 0; i < 210; i++)
        {
            _ = h.Base.AddContact(company: "Customer " + i.ToString(CultureInfo.InvariantCulture));
        }

        var result = await h.Index.RebuildAsync(default);

        var chunks = h.Embeddings.Items.Where(e => string.Equals(e.SourceType, "invoice", StringComparison.Ordinal)).OrderBy(e => e.ChunkIndex).ToList();
        Assert.True(chunks.Count >= 3);
        Assert.Equal(Enumerable.Range(0, chunks.Count), chunks.Select(c => c.ChunkIndex));
        Assert.Equal(h.Embeddings.Items.Count, result.Indexed);
        Assert.True(h.Base.Saves >= 2);
    }

    [Fact]
    public async Task Search_ReturnsTheMostSimilarPassagesFirstWithTheirRoute()
    {
        var h = Populated(out var invoice, out _);
        _ = await h.Index.RebuildAsync(default);

        var found = await h.Index.SearchAsync("invoice INV-77 total 250.50 CHF", 3, default);

        Assert.Equal(3, found.Count);
        Assert.Equal("invoice", found[0].SourceType);
        Assert.Equal(invoice.Id.ToString("D"), found[0].SourceId);
        Assert.Equal("/invoices/" + invoice.Id.ToString("D"), found[0].Route);
        Assert.Equal(found.OrderByDescending(p => p.Score).Select(p => p.Score), found.Select(p => p.Score));
        Assert.Single(await h.Index.SearchAsync("invoice INV-77", 1, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => h.Index.SearchAsync(null!, 1, default));
    }

    [Fact]
    public async Task Search_SkipsVectorsOfAnotherModelAndUnreadableVectors()
    {
        var h = new AiCopilotHarness();
        h.Embeddings.Items.Add(new AiEmbedding("invoice", "1", 0, "other model", new string('a', 64), "[1,0,0]", 3));
        h.Embeddings.Items.Add(new AiEmbedding("invoice", "2", 0, "broken", new string('b', 64), "not json", LocalHashEmbedder.Dimensions));
        var good = await h.Embedder.EmbedAsync("good passage", default);
        h.Embeddings.Items.Add(new AiEmbedding("invoice", "3", 0, "good passage", new string('c', 64), JsonSerializer.Serialize(good), good.Count));

        var found = await h.Index.SearchAsync("good passage", VectorIndexService.DefaultTopK, default);

        var passage = Assert.Single(found);
        Assert.Equal("3", passage.SourceId);
        Assert.Equal(1.0, passage.Score, 3);
        Assert.Null(passage.Route);
    }

    private static AiCopilotHarness Populated(out Invoice invoice, out Quote quote)
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Rossi SA");
        invoice = h.AddInvoice(contact, "INV-77", 250.5m, configure: i =>
        {
            i.SetDueDate(new DateOnly(2026, 7, 15));
            i.SetNotes("Pay by transfer");
        });
        quote = new Quote(contact.Id, "Q-1", AiCopilotHarness.Today, "CHF");
        h.Quotes.Items.Add(quote);
        return h;
    }
}
