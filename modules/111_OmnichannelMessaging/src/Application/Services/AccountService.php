<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Gateways\Dto\GatewayResult;
use Modules\OmnichannelMessaging\Gateways\GatewayResolver;
use Modules\OmnichannelMessaging\Gateways\TelegramBotGateway;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Creates, updates and tests the channel accounts of a company. Credentials are merged key by key (an empty value keeps the stored secret), at most one
 * account per channel family is the default, and a new account receives the standard templates.
 */
final class AccountService
{
    public function __construct(
        private readonly GatewayResolver $gateways,
        private readonly TelegramBotGateway $telegram,
        private readonly DefaultTemplateProvisioner $templates,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): OmnichannelMessagingAccount
    {
        $account = DB::transaction(function () use ($data, $userId): OmnichannelMessagingAccount {
            $account = new OmnichannelMessagingAccount;
            $this->fill($account, $data);
            $account->created_by = $userId;
            $account->updated_by = $userId;
            $account->webhook_secret ??= Str::random(40);
            $account->save();

            $this->settleDefault($account);

            return $account;
        });

        $this->templates->provision($account);

        return $account;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(OmnichannelMessagingAccount $account, array $data, ?string $userId): OmnichannelMessagingAccount
    {
        return DB::transaction(function () use ($account, $data, $userId): OmnichannelMessagingAccount {
            $this->fill($account, $data);
            $account->updated_by = $userId;
            $account->save();

            $this->settleDefault($account);

            return $account->refresh();
        });
    }

    public function delete(OmnichannelMessagingAccount $account): void
    {
        $account->delete();
    }

    /**
     * Checks the credentials at the provider; for Telegram it can also point the bot at the webhook URL of the account.
     *
     * @return array{ok: bool, message: string}
     */
    public function testConnection(OmnichannelMessagingAccount $account, bool $registerWebhook = false): array
    {
        $result = $this->gateways->for($account->channel_type)->testConnection($account);

        if ($result->ok && $registerWebhook && $account->channel_type === ChannelType::TelegramBot) {
            $registered = $this->telegram->registerWebhook($account, $this->webhookUrl($account));

            if (! $registered->ok) {
                return $this->outcome($registered);
            }

            if ($result->externalMessageId !== null && $result->externalMessageId !== '') {
                $account->forceFill(['telegram_bot_username' => $result->externalMessageId])->save();
            }
        }

        return $this->outcome($result);
    }

    public function webhookUrl(OmnichannelMessagingAccount $account): string
    {
        $route = match ($account->channel_type->family()) {
            'whatsapp' => 'omnichannel.webhooks.whatsapp.receive',
            'telegram' => 'omnichannel.webhooks.telegram',
            default => 'omnichannel.webhooks.sms',
        };

        return route($route, ['accountId' => $account->id]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function fill(OmnichannelMessagingAccount $account, array $data): void
    {
        $plain = ['channel_type', 'display_name', 'waba_phone_number_id', 'waba_business_account_id', 'telegram_bot_username', 'alphanumeric_sender_id', 'agcom_alias_registration_code', 'opt_out_keywords', 'fallback_delay_minutes', 'is_active', 'is_default_for_channel'];

        foreach ($plain as $key) {
            if (array_key_exists($key, $data)) {
                $account->setAttribute($key, $data[$key]);
            }
        }

        $account->fallback_delay_minutes ??= (int) config('omnichannel.fallback.default_delay_minutes', 5);

        if (isset($data['opt_out_keywords']) && is_array($data['opt_out_keywords'])) {
            $account->opt_out_keywords = array_values(array_unique(array_map(static fn (mixed $word): string => mb_strtoupper(trim((string) $word)), array_filter($data['opt_out_keywords'], static fn (mixed $word): bool => trim((string) $word) !== ''))));
        }

        $credentials = (array) ($account->api_credentials_encrypted ?? []);

        foreach ((array) ($data['credentials'] ?? []) as $key => $value) {
            if (is_string($value) && trim($value) !== '') {
                $credentials[(string) $key] = trim($value);
            }
        }

        if (isset($data['verify_token']) && is_string($data['verify_token']) && trim($data['verify_token']) !== '') {
            $credentials['verify_token'] = trim($data['verify_token']);
        }

        $account->api_credentials_encrypted = $credentials === [] ? null : $credentials;

        if (isset($data['webhook_secret']) && is_string($data['webhook_secret']) && trim($data['webhook_secret']) !== '') {
            $account->webhook_secret = trim($data['webhook_secret']);
        }
    }

    private function settleDefault(OmnichannelMessagingAccount $account): void
    {
        if (! $account->is_default_for_channel) {
            return;
        }

        $family = array_values(array_map(static fn (ChannelType $type): string => $type->value, array_filter(ChannelType::cases(), static fn (ChannelType $type): bool => $type->family() === $account->channel_type->family())));

        OmnichannelMessagingAccount::query()->whereIn('channel_type', $family)->where('id', '!=', $account->id)->where('is_default_for_channel', true)->update(['is_default_for_channel' => false]);
    }

    /**
     * @return array{ok: bool, message: string}
     */
    private function outcome(GatewayResult $result): array
    {
        return ['ok' => $result->ok, 'message' => $result->ok ? __('omnichannel_errors.connection_ok') : __('omnichannel_errors.connection_failed', ['reason' => (string) $result->error])];
    }
}
