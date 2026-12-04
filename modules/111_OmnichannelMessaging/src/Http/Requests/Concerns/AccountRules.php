<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;

/**
 * The fields of a channel account, shared by the create and update requests.
 */
trait AccountRules
{
    /**
     * @return array<string, mixed>
     */
    protected function accountRules(bool $creating): array
    {
        $required = $creating ? 'required' : 'sometimes';

        return [
            'channel_type' => [$required, 'string', Rule::in(ChannelType::values())],
            'display_name' => [$required, 'string', 'max:160'],
            'waba_phone_number_id' => ['nullable', 'string', 'max:60', 'regex:/^\d+$/'],
            'waba_business_account_id' => ['nullable', 'string', 'max:60', 'regex:/^\d+$/'],
            'telegram_bot_username' => ['nullable', 'string', 'max:120', 'regex:/^@?[A-Za-z0-9_]{3,64}$/'],
            'alphanumeric_sender_id' => ['nullable', 'string', 'max:11', 'regex:/^[A-Za-z0-9 ]{1,11}$/'],
            'agcom_alias_registration_code' => ['nullable', 'string', 'max:60'],
            'credentials' => ['sometimes', 'array'],
            'credentials.access_token' => ['nullable', 'string', 'max:1000'],
            'credentials.bot_token' => ['nullable', 'string', 'max:300'],
            'credentials.api_key' => ['nullable', 'string', 'max:300'],
            'credentials.api_secret' => ['nullable', 'string', 'max:300'],
            'credentials.account_sid' => ['nullable', 'string', 'max:100'],
            'credentials.auth_token' => ['nullable', 'string', 'max:300'],
            'credentials.user_key' => ['nullable', 'string', 'max:300'],
            'credentials.numeric_sender' => ['nullable', 'string', 'max:20'],
            'credentials.messaging_service_sid' => ['nullable', 'string', 'max:100'],
            'webhook_secret' => ['nullable', 'string', 'min:8', 'max:200'],
            'verify_token' => ['nullable', 'string', 'min:8', 'max:200'],
            'opt_out_keywords' => ['sometimes', 'array', 'max:20'],
            'opt_out_keywords.*' => ['string', 'max:30'],
            'fallback_delay_minutes' => ['sometimes', 'integer', 'min:'.(int) config('omnichannel.fallback.min_delay_minutes', 1), 'max:'.(int) config('omnichannel.fallback.max_delay_minutes', 1440)],
            'is_active' => ['sometimes', 'boolean'],
            'is_default_for_channel' => ['sometimes', 'boolean'],
        ];
    }
}
