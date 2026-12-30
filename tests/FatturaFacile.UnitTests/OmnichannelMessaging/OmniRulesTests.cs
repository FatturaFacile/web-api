// <copyright file="OmniRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>The pure rules of omnichannel messaging.</summary>
public sealed class OmniRulesTests
{
    /// <summary>Placeholders are found, checked and filled.</summary>
    [Fact]
    public void Placeholders_AreCheckedAndRendered()
    {
        var values = new Dictionary<string, string?>(StringComparer.Ordinal) { ["1"] = "Anna", ["2"] = " " };

        Assert.Equal([1, 2], OmniTemplateText.Placeholders("{{ 2 }} {{1}} {{2}}"));
        Assert.True(OmniTemplateText.IsSequential("none"));
        Assert.False(OmniTemplateText.IsSequential("{{1}} {{3}}"));
        Assert.Equal("Anna {{2}}", OmniTemplateText.Render("{{1}} {{2}}", values));
        Assert.Equal("{{1}}", OmniTemplateText.Render("{{1}}", values: null));
    }

    /// <summary>Callback addresses follow the channel family.</summary>
    [Fact]
    public void WebhookAddress_FollowsTheFamily()
    {
        var id = Guid.CreateVersion7();

        var address = OmniWebhookAddress.For(new Uri("https://api.example/"), OmniChannelTypes.SmsSkebby, id);

        Assert.Equal($"https://api.example/api/v1/webhooks/omnichannel/sms/{id:D}", address);
    }

    /// <summary>Only the members that were sent are marked.</summary>
    [Fact]
    public void Input_TracksSentMembers()
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        var input = JsonSerializer.Deserialize<OmniAccountInput>("{\"telegram_bot_username\":null}", options)!;

        Assert.True(input.Has(nameof(OmniAccountInput.TelegramBotUsername)));
        Assert.False(input.Has(nameof(OmniAccountInput.DisplayName)));
    }

    /// <summary>The validators refuse unsafe or unknown values.</summary>
    [Fact]
    public void Validators_RefuseBadValues()
    {
        var account = new CreateOmniAccountCommandValidator().Validate(new CreateOmniAccountCommand(new OmniAccountInput
        {
            ChannelType = "fax",
            Credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["account_sid"] = "a/b" },
            FallbackDelayMinutes = 0,
        }));
        var template = new UpdateOmniTemplateCommandValidator().Validate(new UpdateOmniTemplateCommand(Guid.NewGuid(), new OmniTemplateInput
        {
            BodyText = "{{2}}",
            InteractiveButtons = [new OmniButton("ok", "url", "Go", "javascript:alert(1)")],
        }));
        var preview = new PreviewOmniTemplateQueryValidator().Validate(new PreviewOmniTemplateQuery(TemplateId: null, BodyText: null, InteractiveButtons: null, Variables: null));

        Assert.Equal(["channel_type", "credentials", "display_name", "fallback_delay_minutes"], account.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
        Assert.Equal(2, template.Errors.Count);
        Assert.False(preview.IsValid);
    }
}
