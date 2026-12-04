<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Application\Services\EbillNotificationProcessor;
use Modules\SwissEbill\Application\Services\EbillTransmissionLifecycle;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Exceptions\EbillGatewayException;
use Modules\SwissEbill\Domain\Exceptions\InvalidTransitionException;
use Modules\SwissEbill\Domain\Repositories\EbillTransmissionRepositoryInterface;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;
use Modules\SwissEbill\Models\EbillTransmission;
use Throwable;

/**
 * The polling side of the status transitions (the webhook is the push side): for every active biller profile the in-flight transmissions are asked their
 * status with the credentials of that biller and the notifications are applied through the same processor as the webhook (idempotent, ordered). Then the
 * stalled ones run their fallback: an eBill that the debtor did not approve within the delay of the biller goes out through the fallback channel.
 */
final class EbillHubSyncService
{
    public function __construct(
        private readonly EbillTransmissionRepositoryInterface $transmissions,
        private readonly EbillGatewayFactory $gateways,
        private readonly EbillNotificationProcessor $processor,
        private readonly EbillFallbackExecutor $fallback,
    ) {}

    /**
     * @return array{polled: int, applied: int, failed: int, fallbacks: int}
     */
    public function syncCurrentTenant(): array
    {
        $result = ['polled' => 0, 'applied' => 0, 'failed' => 0, 'fallbacks' => 0];
        $profiles = EbillBillerProfile::query()->where('active', true)->get()->keyBy('id');

        foreach ($this->transmissions->inFlight() as $transmission) {
            $profile = $profiles->get((string) $transmission->biller_profile_id);

            if ($profile === null || $transmission->six_transaction_id === null) {
                continue;
            }

            $result['polled']++;
            $this->poll($transmission, $profile, $result);
        }

        foreach ($profiles as $profile) {
            $result['fallbacks'] += $this->stalledFallbacks($profile);
        }

        return $result;
    }

    /**
     * Runs the fallback of one transmission on user request (the monitor action).
     *
     * @return array{method: string, email_sent: bool, postal_queued: bool}
     *
     * @throws HubException transmission_not_in_hub (422), fallback_already_executed (409), fallback_not_allowed (409)
     */
    public function triggerFallback(EbillTransmission $transmission, string $reason = 'forced'): array
    {
        $profile = $transmission->biller_profile_id !== null ? EbillBillerProfile::query()->find($transmission->biller_profile_id) : null;

        if ($profile === null) {
            throw HubException::because('transmission_not_in_hub');
        }

        if ($transmission->status === EbillTransmissionStatus::PaidReconciled) {
            throw HubException::because('fallback_not_allowed', [], 409);
        }

        return $this->fallback->execute($transmission, $profile, $reason);
    }

    /**
     * @param  array{polled: int, applied: int, failed: int, fallbacks: int}  $result
     */
    private function poll(EbillTransmission $transmission, EbillBillerProfile $profile, array &$result): void
    {
        $setting = $profile->toGatewaySetting();

        try {
            $notifications = $this->gateways->for($setting)->fetchStatus($setting, (string) $transmission->six_transaction_id);
        } catch (EbillGatewayException|EbillException) {
            $result['failed']++;

            return;
        }

        foreach ($notifications as $notification) {
            try {
                $outcome = $this->processor->process($setting, $notification, EbillEventSource::GatewayPoll);
            } catch (InvalidTransitionException|EbillException) {
                // An impossible or unknown notification is left for the next run (and for the user to see on the timeline).
                continue;
            }

            if ($outcome['outcome'] === EbillTransmissionLifecycle::OUTCOME_APPLIED) {
                $result['applied']++;
            }
        }
    }

    private function stalledFallbacks(EbillBillerProfile $profile): int
    {
        if ($profile->fallback_delay_hours <= 0) {
            return 0;
        }

        $count = 0;
        $stalled = EbillTransmission::query()
            ->where('biller_profile_id', $profile->id)
            ->whereIn('status', [EbillTransmissionStatus::Transmitted->value, EbillTransmissionStatus::DeliveredToEbanking->value])
            ->whereNull('fallback_executed_at')
            ->where('submission_timestamp', '<', now()->subHours($profile->fallback_delay_hours))
            ->get();

        foreach ($stalled as $transmission) {
            try {
                $this->fallback->execute($transmission, $profile, 'not_approved');
                $count++;
            } catch (Throwable) {
                // The customer has no address to reach (or the mail failed): the transmission stays visible in the monitor, the next run retries.
                continue;
            }
        }

        return $count;
    }
}
