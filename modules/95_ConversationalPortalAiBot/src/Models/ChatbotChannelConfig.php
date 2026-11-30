<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Tenant configuration of one chat channel (portal widget, public web widget, WhatsApp Business bridge or Telegram bridge): locales, persona, hours, handoff thresholds, rate limit, tool matrix and appearance. The credentials and the webhook secret are encrypted at rest.
 *
 * @property string $name
 * @property string $channel
 * @property string $public_key
 * @property bool $is_enabled
 * @property list<string> $enabled_locales
 * @property string $default_locale
 * @property array<string, mixed>|null $persona
 * @property array<string, mixed>|null $business_hours
 * @property float $handoff_sentiment_threshold
 * @property int $max_fallback_turns
 * @property list<string>|null $human_request_triggers
 * @property int $rate_limit_per_minute
 * @property array<string, list<string>>|null $allowed_tools
 * @property array<string, mixed>|null $widget_appearance
 * @property array<string, mixed>|null $credentials
 * @property string|null $webhook_secret
 */
final class ChatbotChannelConfig extends BaseEnterpriseModel
{
    protected $table = 'chatbot_channel_configs';

    protected $hidden = ['credentials', 'webhook_secret'];

    protected function casts(): array
    {
        return [
            'enabled_locales' => 'array',
            'persona' => 'array',
            'business_hours' => 'array',
            'handoff_sentiment_threshold' => 'float',
            'max_fallback_turns' => 'integer',
            'human_request_triggers' => 'array',
            'rate_limit_per_minute' => 'integer',
            'allowed_tools' => 'array',
            'widget_appearance' => 'array',
            'is_enabled' => 'boolean',
            'credentials' => 'encrypted:array',
            'webhook_secret' => 'encrypted',
        ];
    }
}
