<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\ValidationException;
use Modules\OmnichannelMessaging\Application\Support\ComplianceReport;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Telecom\ComplianceContext;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;
use Modules\OmnichannelMessaging\Domain\Telecom\TelecomStrategyResolver;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Asks the telecom and privacy strategy of the recipient whether a message of a category may be sent through an account, with the consent on file.
 */
final class ComplianceChecker
{
    public function __construct(
        private readonly TelecomStrategyResolver $strategies,
        private readonly ConsentService $consents,
        private readonly E164PhoneNumberNormalizer $phones,
        private readonly TenantContext $tenant,
    ) {}

    public function check(OmnichannelMessagingAccount $account, ?string $phoneE164, MessageCategory $category, bool $hasTransactionalRelationship, ?string $consentKey = null): ComplianceReport
    {
        $strategy = $this->strategies->resolve($phoneE164, (string) $this->tenant->getTenant()?->country);
        $consentKey ??= $phoneE164;
        $consent = $consentKey === null ? null : $this->consents->find($consentKey, $account->channel_type->family());

        $decision = $strategy->evaluate(new ComplianceContext(
            $phoneE164,
            $account->channel_type,
            $category,
            $consent->utility_opt_in ?? false,
            $consent->marketing_opt_in ?? false,
            $consent?->isOptedOut() ?? false,
            $hasTransactionalRelationship,
            $account->alphanumeric_sender_id,
            $account->agcom_alias_registration_code,
            $account->credential('numeric_sender') ?? (config('omnichannel.sms.certified_numeric_sender') ?: null),
        ));

        return new ComplianceReport($decision, $strategy, $consent, $phoneE164);
    }

    /**
     * @throws ValidationException when the strategy refuses the send
     */
    public function assertAllowed(ComplianceReport $report, string $field = 'recipient_phone'): void
    {
        if (! $report->allowed()) {
            throw ValidationException::withMessages([$field => __('omnichannel_errors.compliance.'.$report->decision->reason)]);
        }
    }

    /**
     * The key the consent register uses for a recipient: the E.164 phone, or "tg:<chat id>" for a Telegram chat without a number.
     */
    public function consentKey(?string $phoneE164, ?string $telegramChatId): ?string
    {
        return $phoneE164 ?? ($telegramChatId === null ? null : 'tg:'.$telegramChatId);
    }

    public function normalizePhone(?string $raw): ?string
    {
        return $this->phones->normalize($raw, (string) ($this->tenant->getTenant()?->country ?: 'CH'));
    }
}
