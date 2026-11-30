<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Str;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;

/**
 * Configuration of the chat channels of a company, and the resolution of the public key a widget or a webhook presents to the company it belongs to.
 */
final class ChannelConfigService
{
    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @return Collection<int, ChatbotChannelConfig>
     */
    public function list(): Collection
    {
        return ChatbotChannelConfig::query()->orderBy('channel')->orderBy('name')->get();
    }

    public function find(string $id): ChatbotChannelConfig
    {
        return ChatbotChannelConfig::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): ChatbotChannelConfig
    {
        $config = ChatbotChannelConfig::query()->create($this->attributes($data) + [
            'public_key' => Str::random(40),
            'webhook_secret' => in_array($data['channel'] ?? null, [ChannelType::Whatsapp->value, ChannelType::Telegram->value], true) ? Str::random(40) : null,
        ]);

        // The database defaults (enabled, thresholds, limits) are part of what the caller gets back.
        return $config->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): ChatbotChannelConfig
    {
        $config = $this->find($id);
        $config->fill($this->attributes($data))->save();

        return $config;
    }

    public function delete(string $id): void
    {
        $this->find($id)->delete();
    }

    /**
     * New public key (the widget snippet and the webhook URL change; the old ones stop working).
     */
    public function rotateKey(string $id): ChatbotChannelConfig
    {
        $config = $this->find($id);
        $config->forceFill(['public_key' => Str::random(40)])->save();

        return $config;
    }

    /**
     * The enabled configuration behind a public key, with the tenant context bound to its company. Null when the key is unknown or the channel is off.
     */
    public function resolvePublicKey(string $publicKey, ?ChannelType $channel = null): ?ChatbotChannelConfig
    {
        $config = $this->tenants->runWithoutTenant(
            static fn (): ?ChatbotChannelConfig => ChatbotChannelConfig::withoutGlobalScopes()
                ->where('public_key', $publicKey)
                ->where('is_enabled', true)
                ->when($channel !== null, static fn ($query) => $query->where('channel', $channel?->value))
                ->first(),
        );

        if ($config === null || $config->tenant_id === null) {
            return null;
        }

        $tenant = Tenant::query()->find($config->tenant_id);

        if ($tenant === null) {
            return null;
        }

        $this->tenants->setTenant($tenant);

        return $config;
    }

    /**
     * The configuration of a channel of the active company, an enabled one first (the portal widget uses the portal one when the company has set it up).
     */
    public function forChannel(ChannelType $channel): ?ChatbotChannelConfig
    {
        return ChatbotChannelConfig::query()->where('channel', $channel->value)->orderByDesc('is_enabled')->orderBy('created_at')->first();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'name', 'channel', 'is_enabled', 'enabled_locales', 'default_locale', 'persona', 'business_hours', 'handoff_sentiment_threshold', 'max_fallback_turns',
            'human_request_triggers', 'rate_limit_per_minute', 'allowed_tools', 'widget_appearance', 'credentials', 'webhook_secret',
        ]));
    }
}
