<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OmnichannelMessaging\Application\Services\AccountService;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * An account without its secrets: only the fact that credentials are stored is exposed.
 *
 * @mixin OmnichannelMessagingAccount
 */
final class AccountResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'channel_type' => $this->channel_type->value,
            'display_name' => $this->display_name,
            'waba_phone_number_id' => $this->waba_phone_number_id,
            'waba_business_account_id' => $this->waba_business_account_id,
            'telegram_bot_username' => $this->telegram_bot_username,
            'alphanumeric_sender_id' => $this->alphanumeric_sender_id,
            'agcom_alias_registration_code' => $this->agcom_alias_registration_code,
            'opt_out_keywords' => $this->effectiveOptOutKeywords(),
            'fallback_delay_minutes' => $this->fallback_delay_minutes,
            'is_active' => $this->is_active,
            'is_default_for_channel' => $this->is_default_for_channel,
            'has_credentials' => ! empty($this->api_credentials_encrypted),
            'webhook_url' => app(AccountService::class)->webhookUrl($this->resource),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
