<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;

/**
 * @mixin ChatbotChannelConfig
 */
final class ChannelConfigResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'name' => $this->name,
            'channel' => $this->channel,
            'public_key' => $this->public_key,
            'is_enabled' => $this->is_enabled,
            'enabled_locales' => $this->enabled_locales,
            'default_locale' => $this->default_locale,
            'persona' => $this->persona ?? [],
            'business_hours' => $this->business_hours ?? [],
            'handoff_sentiment_threshold' => $this->handoff_sentiment_threshold,
            'max_fallback_turns' => $this->max_fallback_turns,
            'human_request_triggers' => $this->human_request_triggers ?? [],
            'rate_limit_per_minute' => $this->rate_limit_per_minute,
            'allowed_tools' => $this->allowed_tools ?? [],
            'widget_appearance' => $this->widget_appearance ?? [],
            'has_credentials' => ! empty($this->credentials),
            'has_webhook_secret' => $this->webhook_secret !== null,
            'webhook_path' => in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/'.$this->channel.'/'.$this->public_key : null,
        ];
    }
}
