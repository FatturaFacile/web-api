<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Models\Contact;
use Illuminate\Support\Carbon;
use InvalidArgumentException;
use Modules\PagoPaEbillHub\Application\Queries\VerifyEbillRecipientSubscriptionQuery;
use Modules\PagoPaEbillHub\Domain\Enums\SubscriptionStatus;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;
use Modules\SwissEbill\Application\Dto\ParticipantLookupCriteria;
use Modules\SwissEbill\Application\Dto\ParticipantRecord;
use Modules\SwissEbill\Domain\Enums\EbillParticipantStatus;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;

/**
 * Recipient discovery: asks the participant directory of the biller's network (live) and caches the answer per customer and biller, so the dispatch and
 * the UI know without a call whether the customer takes eBills and whether a standing approval (automatic payment of the biller's bills) is in place.
 */
final class EbillRecipientDirectoryService
{
    public function __construct(private readonly EbillGatewayFactory $gateways) {}

    /**
     * @throws HubException biller_not_found (404), lookup_identifier_missing, gateway_error (502)
     */
    public function verify(VerifyEbillRecipientSubscriptionQuery $query): EbillRecipientSubscription
    {
        $profile = EbillBillerProfile::query()->find($query->billerProfileId) ?? throw HubException::because('biller_not_found', [], 404);
        $contact = $query->customerId !== null ? Contact::query()->findOrFail($query->customerId) : null;

        $subscription = $contact !== null
            ? EbillRecipientSubscription::query()->where('biller_profile_id', $profile->id)->where('customer_id', $contact->id)->first()
            : null;

        if ($subscription !== null && ! $query->forceRefresh && $this->isFresh($subscription)) {
            return $subscription;
        }

        $criteria = $this->criteria($query, $contact);
        $setting = $profile->toGatewaySetting();

        try {
            $record = $this->gateways->for($setting)->lookupParticipant($setting, $criteria);
        } catch (EbillException $e) {
            throw HubException::because('gateway_error', ['reason' => $e->errorCode()], 502);
        }

        $status = $this->status($record);
        $attributes = [
            'tenant_id' => $profile->tenant_id,
            'ebill_account_id' => $record?->participantId,
            'lookup_email' => $query->email ?? $contact?->email,
            'lookup_uid' => $query->uid ?? $contact?->uid_number,
            'subscription_status' => $status,
            'standing_approval_active' => $status === SubscriptionStatus::Active && $profile->standing_approval_enabled,
            'last_verified_at' => now(),
        ];

        if ($contact !== null && $record !== null) {
            // The payload builder of the eBill reads the participant of the customer record.
            $contact->forceFill([
                'ebill_recipient_id' => $record->participantId,
                'ebill_status' => $record->status->value,
                'ebill_channel_type' => $record->channelType?->value,
                'ebill_verified_at' => now(),
            ])->save();
        }

        if ($contact === null) {
            // A lookup without a customer is not stored (nothing to attach it to): the transient answer is returned.
            return (new EbillRecipientSubscription)->forceFill($attributes + ['biller_profile_id' => $profile->id]);
        }

        return EbillRecipientSubscription::query()->updateOrCreate(['biller_profile_id' => $profile->id, 'customer_id' => $contact->id], $attributes);
    }

    private function isFresh(EbillRecipientSubscription $subscription): bool
    {
        $hours = max(1, (int) config('pagopa_ebill.recipient_cache_hours', 24));

        return $subscription->last_verified_at instanceof Carbon && $subscription->last_verified_at->greaterThan(now()->subHours($hours));
    }

    /**
     * @throws HubException lookup_identifier_missing, uid_invalid
     */
    private function criteria(VerifyEbillRecipientSubscriptionQuery $query, ?Contact $contact): ParticipantLookupCriteria
    {
        try {
            $account = $query->ebillAccountId ?? $contact?->ebill_recipient_id;

            if ($account !== null && $account !== '') {
                return ParticipantLookupCriteria::participantId((string) $account);
            }

            $uid = $query->uid ?? $contact?->uid_number;

            if ($uid !== null && $uid !== '') {
                return ParticipantLookupCriteria::uid((string) $uid);
            }
        } catch (InvalidArgumentException) {
            throw HubException::because('uid_invalid');
        }

        $email = $query->email ?? $contact?->email;

        if ($email !== null && $email !== '') {
            return ParticipantLookupCriteria::email((string) $email);
        }

        throw HubException::because('lookup_identifier_missing');
    }

    private function status(?ParticipantRecord $record): SubscriptionStatus
    {
        if ($record === null) {
            return SubscriptionStatus::NotSubscribed;
        }

        return match ($record->status) {
            EbillParticipantStatus::Enrolled => SubscriptionStatus::Active,
            EbillParticipantStatus::PendingOptIn => SubscriptionStatus::PendingConsent,
            EbillParticipantStatus::Suspended => SubscriptionStatus::Blocked,
            EbillParticipantStatus::NotEnrolled, EbillParticipantStatus::Unknown => SubscriptionStatus::NotSubscribed,
        };
    }
}
