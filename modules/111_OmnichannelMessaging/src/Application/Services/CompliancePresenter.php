<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Telecom\ItAgcomAliasSmsGdprStrategy;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

/**
 * The consent and compliance panel of the inbox: jurisdiction, strategy, what may be sent (utility, marketing), the opt-out state, the alias status of
 * the SMS sender in Italy and the warnings, as the keys of the frontend translations.
 */
final class CompliancePresenter
{
    private const array REASON_KEYS = [
        'opted_out' => 'opted_out_blocked',
        'ch_marketing_opt_in_required' => 'marketing_opt_in_required',
        'it_marketing_opt_in_required' => 'marketing_opt_in_required',
        'intl_marketing_opt_in_required' => 'marketing_opt_in_required',
        'ch_no_relationship' => 'no_customer_relationship',
        'it_no_relationship' => 'no_customer_relationship',
        'intl_no_relationship' => 'no_customer_relationship',
        'ch_not_mobile' => 'invalid_mobile_number',
        'it_not_mobile' => 'invalid_mobile_number',
        'it_alias_spoofing_blocked' => 'alias_not_registered',
        'it_alias_unregistered' => 'alias_not_registered',
        'it_alias_unregistered_numeric_fallback' => 'alias_not_registered',
    ];

    public function __construct(private readonly ComplianceChecker $compliance, private readonly ConsentService $consents) {}

    /**
     * @return array<string, mixed>
     */
    public function present(ConversationThread $thread): array
    {
        $account = $thread->account;
        $phone = $thread->recipient_phone_e164;
        $consentKey = $this->compliance->consentKey($phone, $thread->recipient_telegram_chat_id);
        $relationship = $thread->linked_entity_id !== null || $thread->last_inbound_at !== null;

        $consents = $consentKey === null ? [] : OmnichannelContactConsent::query()->where('phone_e164', $consentKey)->orderBy('channel_type')->get()->all();

        if ($account === null) {
            return $this->unconfigured($consents);
        }

        $utility = $this->compliance->check($account, $phone, MessageCategory::Utility, $relationship, $consentKey);
        $marketing = $this->compliance->check($account, $phone, MessageCategory::Marketing, $relationship, $consentKey);
        $consent = $utility->consent ?? $this->consents->find($consentKey ?? '', $account->channel_type->family());

        $warnings = array_merge($utility->decision->warnings, $utility->allowed() ? [] : [(string) $utility->decision->reason]);

        return [
            'jurisdiction' => $utility->strategy->jurisdiction(),
            'strategy' => $utility->strategy->code(),
            'utility_allowed' => $utility->allowed(),
            'marketing_allowed' => $marketing->allowed(),
            'opted_out' => $consent?->isOptedOut() ?? false,
            'alias_status' => $this->aliasStatus($utility->strategy, $account->channel_type, $account->alphanumeric_sender_id, $account->agcom_alias_registration_code),
            'warnings' => $this->keys($warnings),
            'consents' => $consents,
        ];
    }

    private function aliasStatus(object $strategy, ChannelType $channel, ?string $alias, ?string $code): string
    {
        if (! $strategy instanceof ItAgcomAliasSmsGdprStrategy || ! $channel->isSms() || $alias === null || $alias === '') {
            return 'not_applicable';
        }

        return $strategy->isAliasRegistered($code) ? 'registered' : 'unregistered';
    }

    /**
     * @param  list<OmnichannelContactConsent>  $consents
     * @return array<string, mixed>
     */
    private function unconfigured(array $consents): array
    {
        return ['jurisdiction' => 'INTL', 'strategy' => 'generic', 'utility_allowed' => false, 'marketing_allowed' => false, 'opted_out' => false, 'alias_status' => 'not_applicable', 'warnings' => [], 'consents' => $consents];
    }

    /**
     * @param  list<string>  $reasons
     * @return list<string>
     */
    private function keys(array $reasons): array
    {
        $keys = [];

        foreach ($reasons as $reason) {
            if (isset(self::REASON_KEYS[$reason])) {
                $keys[] = 'omnichannel.compliance.'.self::REASON_KEYS[$reason];
            }
        }

        return array_values(array_unique($keys));
    }
}
