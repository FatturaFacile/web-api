// <copyright file="ElectronicSignatureEnvelopesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The envelopes of the electronic signature module: creating them by upload or from a business document, the rules of the tiers,
/// the list and its filters, the dashboard, sending, reminding and the guards of the routes.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureEnvelopesTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    [Fact]
    public async Task Create_StoresADraft_AndTheListAndTheDashboardShowIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = Mail("anna");
        var second = Mail("bruno");

        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "Anna Rossi", first), .. Recipient(1, "Bruno Bianchi", second)], send: false);
        var id = envelope.GetProperty("id").GetString()!;

        Assert.Equal("draft", envelope.GetProperty("status").GetString());
        Assert.Equal("native", envelope.GetProperty("provider").GetString());
        Assert.Equal("pades", envelope.GetProperty("document_format").GetString());
        Assert.Equal("FES", envelope.GetProperty("required_level").GetString());
        Assert.False(envelope.GetProperty("has_signed_document").GetBoolean());
        Assert.Equal(2, envelope.GetProperty("recipients").GetArrayLength());
        Assert.Equal("waiting", envelope.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("email_link", envelope.RecipientOf(first).GetProperty("auth_method").GetString());
        Assert.Equal(0, factory.Notifier.Count("request", first));

        using var show = await client.GetAtAsync($"{Root}/envelopes/{id}");
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(id, (await show.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());

        foreach (var query in new[] { "status=draft", "level=FES", "jurisdiction=eIDAS", "provider=native", "signable_type=upload", "search=Anna", $"search={second}", "search=Service" })
        {
            using var list = await client.GetAtAsync($"{Root}/envelopes?{query}");
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
        }

        using var other = await client.GetAtAsync($"{Root}/envelopes?status=completed&signable_id={Guid.NewGuid()}");
        Assert.DoesNotContain((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));

        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        var counters = (await dashboard.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
        Assert.Equal(0, counters.GetProperty("pending").GetInt32());
        Assert.Equal(0, counters.GetProperty("completed_this_month").GetInt32());
        Assert.Equal(0, counters.GetProperty("expiring_soon").GetInt32());
        Assert.Equal(0, counters.GetProperty("declined_or_failed").GetInt32());
    }

    [Fact]
    public async Task Create_WithSend_RoutesSequentially_AndTheDashboardCountsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigSeq");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = Mail("one");
        var second = Mail("two");

        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "One", first, order: 1), .. Recipient(1, "Two", second, order: 2)]);

        Assert.Equal("pending", envelope.GetProperty("status").GetString());
        Assert.Equal("pending", envelope.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("waiting", envelope.RecipientOf(second).GetProperty("status").GetString());
        Assert.Equal(1, factory.Notifier.Count("request", first));
        Assert.Equal(0, factory.Notifier.Count("request", second));
        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        var counters = (await dashboard.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, counters.GetProperty("pending").GetInt32());
        Assert.Equal(0, counters.GetProperty("expiring_soon").GetInt32());
    }

    [Fact]
    public async Task Create_WithParallelRouting_NotifiesEveryRecipientAtOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPar");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = Mail("p1");
        var second = Mail("p2");
        var viewer = Mail("cc");

        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "P One", first), .. Recipient(1, "P Two", second), .. Recipient(2, "Copy", viewer, role: "CC_RECIPIENT")], routing: "parallel");

        Assert.Equal("parallel", envelope.GetProperty("routing_mode").GetString());
        Assert.Equal("pending", envelope.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("pending", envelope.RecipientOf(second).GetProperty("status").GetString());
        Assert.Equal("waiting", envelope.RecipientOf(viewer).GetProperty("status").GetString());
        Assert.Equal(1, factory.Notifier.Count("request", first));
        Assert.Equal(1, factory.Notifier.Count("request", second));
        Assert.Equal(0, factory.Notifier.Count("request", viewer));
    }

    [Fact]
    public async Task Send_StartsADraft_AndRefusesASecondSend()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigSend");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = Mail("later");
        var draft = await client.CreateEnvelopeAsync(Recipient(0, "Later", email), send: false);
        var id = draft.GetProperty("id").GetString()!;

        using var sent = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/send", new { });
        using var again = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/send", new { });
        using var missing = await client.PostAsJsonAsync($"{Root}/envelopes/{Guid.NewGuid()}/send", new { });

        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("pending", (await sent.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, factory.Notifier.Count("request", email));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("signature_envelope_not_draft", await CodeOfAsync(again));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Remind_SendsTheLinkAgain_AndRefusesWhenThereIsNothingToRemindOrTheEnvelopeIsDraft()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigRemind");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = Mail("slow");
        var draft = await client.CreateEnvelopeAsync(Recipient(0, "Slow", email), send: false);
        var draftId = draft.GetProperty("id").GetString()!;

        using var onDraft = await client.PostAsJsonAsync($"{Root}/envelopes/{draftId}/remind", new { });
        Assert.Equal(HttpStatusCode.Conflict, onDraft.StatusCode);
        Assert.Equal("signature_envelope_closed", await CodeOfAsync(onDraft));

        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Slow", email));
        var id = envelope.GetProperty("id").GetString()!;
        using var reminded = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/remind", new { });

        Assert.Equal(HttpStatusCode.OK, reminded.StatusCode);
        Assert.Equal(1, (await reminded.ReadJsonAsync()).GetProperty("data").GetProperty("reminded").GetInt32());
        Assert.Equal(1, factory.Notifier.Count("reminder", email));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var token = factory.Notifier.TokenFor(email);
        using var declined = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = "Not interested" });
        Assert.Equal(HttpStatusCode.OK, declined.StatusCode);
        using var closed = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/remind", new { });
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
    }

    [Fact]
    public async Task Remind_RefusesACompletedEnvelope()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigRemindNone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = Mail("fast");
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Fast", email));
        var id = envelope.GetProperty("id").GetString()!;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var signed = await anonymous.SignAsync(factory.Notifier.TokenFor(email));
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);

        using var closed = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/remind", new { });

        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
        Assert.Equal("signature_envelope_closed", await CodeOfAsync(closed));
    }

    [Fact]
    public async Task Create_RefusesInvalidBodies_WithTheFieldErrors()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync($"{Root}/envelopes", new { });
        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("signable_type"));
        Assert.True(emptyBody.HasError("required_level"));
        Assert.True(emptyBody.HasError("jurisdiction"));
        Assert.True(emptyBody.HasError("recipients"));

        using var broken = await client.PostAsync(new Uri($"{Root}/envelopes", UriKind.Relative), new StringContent("{ not json", System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);

        using var noFile = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "No File", Mail("nofile"))), content: null);
        Assert.True((await noFile.ReadJsonAsync()).HasError("file"));

        var badFields = UploadFields(
            [.. Recipient(0, string.Empty, "not-an-email", phone: "0791234567", method: "carrier_pigeon", order: 99, role: "BOSS")],
            send: false,
            level: "FEX",
            routing: "diagonal",
            ("amount", "-1"),
            ("currency", "EU"),
            ("expiration_days", "400"),
            ("expires_at", "2000-01-01T00:00:00Z"),
            ("locale", "xx"),
            ("reminder_days[0]", "99"),
            ("title", new string('t', 201)));
        using var bad = await client.PostEnvelopeAsync(badFields);
        var badBody = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var key in new[] { "required_level", "routing_mode", "amount", "currency", "expiration_days", "expires_at", "title", "recipients.0.full_name", "recipients.0.email", "recipients.0.phone", "recipients.0.role", "recipients.0.auth_method", "recipients.0.signing_order" })
        {
            Assert.True(badBody.HasError(key), key);
        }
    }

    [Fact]
    public async Task Create_RefusesTheRulesOfTheRecipients()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigRecipients");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var same = Mail("same");

        using var duplicate = await client.PostEnvelopeAsync(UploadFields([.. Recipient(0, "A", same), .. Recipient(1, "B", same.ToUpperInvariant())]));
        Assert.Equal("signature_duplicate_recipient", await CodeOfAsync(duplicate));

        using var onlyCopy = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Copy", Mail("copy"), role: "CC_RECIPIENT")));
        Assert.Equal("signature_no_signer", await CodeOfAsync(onlyCopy));

        using var strong = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Strong", Mail("strong")), level: "FEA"));
        Assert.Equal("signature_strong_authentication_required", await CodeOfAsync(strong));

        using var noPhone = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Mobile", Mail("mobile"), method: "sms_otp"), level: "FEA"));
        Assert.Equal("signature_phone_required", await CodeOfAsync(noPhone));

        using var unsupported = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Spid", Mail("spid"), method: "spid_cie"), level: "FEA"));
        Assert.Equal("signature_auth_method_not_supported", await CodeOfAsync(unsupported));

        using var qualified = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Qes", Mail("qes"), phone: "+41791234567", method: "sms_otp"), level: "FEQ"));
        Assert.Equal("signature_level_not_supported", await CodeOfAsync(qualified));

        var tooMany = Enumerable.Range(0, 21).SelectMany(i => Recipient(i, "Person " + i.ToString(CultureInfo.InvariantCulture), Mail("many" + i.ToString(CultureInfo.InvariantCulture))));
        using var many = await client.PostEnvelopeAsync(UploadFields(tooMany));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, many.StatusCode);
        Assert.True((await many.ReadJsonAsync()).HasError("recipients"));
    }

    [Fact]
    public async Task Create_FromABusinessDocument_AppliesThePolicyOfTheTiers()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPolicy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string phone = "+41791230001";
        object[] simple = [new { full_name = "Buyer", email = Mail("buyer") }];
        object[] strong = [new { full_name = "Buyer", email = Mail("strongbuyer"), phone, auth_method = "sms_otp" }];

        using var small = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.SmallOrder, required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        var smallBody = await small.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, small.StatusCode);
        Assert.Equal("purchase_order", smallBody.GetProperty("data").GetProperty("signable_type").GetString());

        using var twice = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.SmallOrder, required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal("signature_envelope_already_open", await CodeOfAsync(twice));

        using var tooWeak = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.AdvancedOrder, required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooWeak.StatusCode);
        Assert.Equal("signature_level_below_policy", await CodeOfAsync(tooWeak));

        using var advanced = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.AdvancedOrder, required_level = "FEA", jurisdiction = "ZertES", recipients = strong });
        Assert.Equal(HttpStatusCode.Created, advanced.StatusCode);

        using var qualified = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.QualifiedOrder, required_level = "FEQ", jurisdiction = "DUAL", recipients = strong });
        Assert.Equal("signature_level_not_supported", await CodeOfAsync(qualified));

        using var unknown = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = Guid.NewGuid(), required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("signature_document_not_found", await CodeOfAsync(unknown));

        using var noSource = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "quote", signable_id = Guid.NewGuid(), required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSource.StatusCode);
        Assert.Equal("signature_source_unavailable", await CodeOfAsync(noSource));

        using var contract = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "employment_contract", signable_id = Guid.NewGuid(), required_level = "FES", jurisdiction = "eIDAS", recipients = simple });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, contract.StatusCode);
    }

    [Fact]
    public async Task Create_RefusesProvidersAndTemplates_ThatThisSliceDoesNotHave()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvider");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var provider = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "P", Mail("prov")), extra: ("provider_config_id", Guid.NewGuid().ToString())));
        using var template = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "T", Mail("tpl")), extra: ("template_id", Guid.NewGuid().ToString())));

        Assert.Equal("signature_provider_not_found", await CodeOfAsync(provider));
        Assert.Equal("signature_template_not_found", await CodeOfAsync(template));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_ReplaysTheFirstResult()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "sig-" + Guid.NewGuid().ToString("N");
        var fields = UploadFields(Recipient(0, "Idem", Mail("idem")), send: false);

        using var first = await client.PostEnvelopeAsync(fields, idempotencyKey: key);
        using var replay = await client.PostEnvelopeAsync(fields, idempotencyKey: key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(),
            (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Create_AcceptsAJsonBodyForAPurchaseOrder_WithTheOptionalFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigJson");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            signable_type = "purchase_order",
            signable_id = FakeSignableDocumentSource.AdvancedOrder,
            required_level = "FEA",
            jurisdiction = "eIDAS",
            routing_mode = "parallel",
            title = "Large order",
            subject = "Please sign",
            message = "Thank you",
            locale = "de-CH",
            expiration_days = 10,
            reminder_days = new[] { 2, 5 },
            send = false,
            recipients = new object[]
            {
                new
                {
                    full_name = "Strong Buyer",
                    email = Mail("jsonbuyer"),
                    phone = "+41791230002",
                    auth_method = "sms_otp",
                    signing_order = 1,
                    identity_metadata = new { fiscal_code = "RSSMRA80A01H501U", ahv_number = "756.1234.5678.97", country = "IT" },
                    signature_box = new { page = 1, x = 0.1, y = 0.8, width = 0.3, height = 0.1 },
                },
            },
        };

        using var response = await client.PostAsJsonAsync($"{Root}/envelopes", body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Large order", data.GetProperty("title").GetString());
        Assert.Equal("Please sign", data.GetProperty("subject").GetString());
        Assert.Equal("de-CH", data.GetProperty("locale").GetString());
        var box = data.GetProperty("recipients")[0].GetProperty("signature_box");
        Assert.Equal(1, box.GetProperty("page").GetInt32());
        Assert.Equal(JsonValueKind.String, data.GetProperty("original_sha256").ValueKind);
    }

    [Fact]
    public async Task Routes_AreGuarded_AndOtherTenantsCannotSeeTheEnvelopes()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigGuardA");
        var foreign = await factory.SeedPurchasesWorldAsync("SigGuardB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Guarded", Mail("guarded")), send: false);
        var id = envelope.GetProperty("id").GetString()!;

        using var readerList = await reader.GetAtAsync($"{Root}/envelopes");
        using var readerShow = await reader.GetAtAsync($"{Root}/envelopes/{id}");
        using var readerCreate = await reader.PostEnvelopeAsync(UploadFields(Recipient(0, "R", Mail("r"))));
        using var readerSend = await reader.PostAsJsonAsync($"{Root}/envelopes/{id}/send", new { });
        using var anonymousList = await anonymous.GetAtAsync($"{Root}/envelopes");
        using var anonymousDashboard = await anonymous.GetAtAsync($"{Root}/dashboard");
        using var foreignShow = await outsider.GetAtAsync($"{Root}/envelopes/{id}");
        using var foreignAudit = await outsider.GetAtAsync($"{Root}/envelopes/{id}/audit");
        using var foreignDownload = await outsider.GetAtAsync($"{Root}/envelopes/{id}/download/original");
        using var foreignRemind = await outsider.PostAsJsonAsync($"{Root}/envelopes/{id}/remind", new { });
        using var foreignList = await outsider.GetAtAsync($"{Root}/envelopes");

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSend.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAudit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRemind.StatusCode);
        Assert.DoesNotContain((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Download_ServesTheOriginal_AndRefusesWhatDoesNotExistYet()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigDownload");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Down", Mail("down")), send: false);
        var id = envelope.GetProperty("id").GetString()!;

        using var original = await client.GetAtAsync($"{Root}/envelopes/{id}/download/original");
        using var signed = await client.GetAtAsync($"{Root}/envelopes/{id}/download/signed");
        using var unknown = await client.GetAtAsync($"{Root}/envelopes/{id}/download/other");

        Assert.Equal(HttpStatusCode.OK, original.StatusCode);
        Assert.Equal(Document, await original.Content.ReadAsStringAsync());
        Assert.Equal("application/pdf", original.Content.Headers.ContentType?.MediaType);
        Assert.Contains("nosniff", original.Headers.GetValues("X-Content-Type-Options"));
        Assert.Equal(HttpStatusCode.NotFound, signed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Graphometric_SealsAHandwrittenSignature_AndRefusesBadInput()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigGraph");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var tablet = Mail("tablet");
        var plain = Mail("plain");
        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "Tablet", tablet, method: "graphometric_tablet"), .. Recipient(1, "Plain", plain)], routing: "parallel");
        var id = envelope.GetProperty("id").GetString()!;
        var tabletId = envelope.RecipientOf(tablet).GetProperty("id").GetString()!;
        var plainId = envelope.RecipientOf(plain).GetProperty("id").GetString()!;
        var path = $"{Root}/envelopes/{id}/recipients";

        using var notRequired = await client.PostAsJsonAsync($"{path}/{plainId}/graphometric", GraphometricBody());
        using var unknown = await client.PostAsJsonAsync($"{path}/{Guid.NewGuid()}/graphometric", GraphometricBody());
        using var few = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", GraphometricBody(3));
        using var quick = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", new { strokes = Enumerable.Range(0, 10).Select(i => new { x = i, y = i, pressure = 0.5, t = i }).ToArray(), canvas = new { width = 600, height = 200 }, consent_terms = true, consent_legal = true });
        using var noConsent = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", new { strokes = Strokes(10), canvas = new { width = 600, height = 200 } });
        using var badImage = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", new { strokes = Strokes(10), canvas = new { width = 600, height = 200 }, consent_terms = true, consent_legal = true, image = "not an image" });

        Assert.Equal("signature_graphometric_not_required", await CodeOfAsync(notRequired));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await few.ReadJsonAsync()).HasError("strokes"));
        Assert.Equal("signature_graphometric_too_short", await CodeOfAsync(quick));
        Assert.True((await noConsent.ReadJsonAsync()).HasError("consent_terms"));
        Assert.True((await badImage.ReadJsonAsync()).HasError("image"));

        using var signed = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", GraphometricBody(20));
        var data = (await signed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("signed", data.GetProperty("status").GetString());
        Assert.Equal("partially_signed", data.GetProperty("envelope_status").GetString());
        Assert.Equal(20, data.GetProperty("features").GetProperty("points").GetInt32());
        Assert.Equal(2, data.GetProperty("features").GetProperty("strokes").GetInt32());

        using var again = await client.PostAsJsonAsync($"{path}/{tabletId}/graphometric", GraphometricBody(20));
        Assert.Equal("signature_already_signed", await CodeOfAsync(again));

        using var audit = await client.GetAtAsync($"{Root}/envelopes/{id}/audit");
        var auditBody = await audit.ReadJsonAsync();
        Assert.True(auditBody.GetProperty("meta").GetProperty("chain_valid").GetBoolean());
        Assert.Contains(auditBody.GetProperty("data").EnumerateArray(), e => string.Equals(e.GetProperty("event").GetString(), "graphometric_captured", StringComparison.Ordinal));
    }

    private static string Mail(string tag) => $"{tag}-{Guid.NewGuid():N}@sign.test";

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;
}
