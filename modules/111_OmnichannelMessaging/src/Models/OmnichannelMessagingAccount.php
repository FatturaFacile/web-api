<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;

/**
 * A connected channel of a company: a WhatsApp Cloud API number, a Telegram bot or an SMS gateway account. Tokens and keys live encrypted in
 * api_credentials_encrypted and are never serialised.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property ChannelType $channel_type
 * @property string $display_name
 * @property string|null $waba_phone_number_id
 * @property string|null $waba_business_account_id
 * @property string|null $telegram_bot_username
 * @property string|null $alphanumeric_sender_id
 * @property string|null $agcom_alias_registration_code
 * @property array<string, mixed>|null $api_credentials_encrypted
 * @property string|null $webhook_secret
 * @property list<string>|null $opt_out_keywords
 * @property int $fallback_delay_minutes
 * @property bool $is_active
 * @property bool $is_default_for_channel
 * @property CarbonInterface|null $created_at
 */
final class OmnichannelMessagingAccount extends BaseEnterpriseModel
{
    protected $table = 'omni_messaging_accounts';

    /** @var list<string> */
    protected $hidden = ['api_credentials_encrypted', 'webhook_secret'];

    protected function casts(): array
    {
        return [
            'channel_type' => ChannelType::class,
            'api_credentials_encrypted' => 'encrypted:array',
            'webhook_secret' => 'encrypted',
            'opt_out_keywords' => 'array',
            'fallback_delay_minutes' => 'integer',
            'is_active' => 'boolean',
            'is_default_for_channel' => 'boolean',
        ];
    }

    /** @return HasMany<ApprovedMessageTemplate, $this> */
    public function templates(): HasMany
    {
        return $this->hasMany(ApprovedMessageTemplate::class, 'account_id');
    }

    public function credential(string $key): ?string
    {
        $value = ($this->api_credentials_encrypted ?? [])[$key] ?? null;

        return is_string($value) && $value !== '' ? $value : null;
    }

    /**
     * @return list<string>
     */
    public function effectiveOptOutKeywords(): array
    {
        $keywords = $this->opt_out_keywords;

        return array_values(array_map('strval', $keywords === null || $keywords === [] ? (array) config('omnichannel.opt_out_keywords', []) : $keywords));
    }
}
