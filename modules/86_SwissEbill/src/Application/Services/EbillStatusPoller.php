<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Application\Services;

use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Exceptions\EbillGatewayException;
use Modules\SwissEbill\Domain\Exceptions\InvalidTransitionException;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;
use Modules\SwissEbill\Domain\Repositories\EbillTransmissionRepositoryInterface;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;
use Modules\SwissEbill\Infrastructure\Jobs\TransmitEbillJob;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * Polling fallback of the webhooks for companies behind a restrictive firewall: asks the gateway for the notifications of every
 * transmission still in flight and feeds them through the same deduplicating processor as the webhook, and sends again the queued
 * transmissions whose job got lost. Runs inside the tenant context of the company; every ready issuer of the company is polled with
 * its own credentials, for the transmissions it sent (transmissions without an issuer belong to the default issuer).
 */
final class EbillStatusPoller
{
    public function __construct(
        private readonly EbillSettingRepositoryInterface $settings,
        private readonly EbillTransmissionRepositoryInterface $transmissions,
        private readonly EbillGatewayFactory $gateways,
        private readonly EbillNotificationProcessor $processor,
    ) {}

    /**
     * @return array{polled: int, applied: int, failed: int, redispatched: int}
     */
    public function pollCurrentTenant(): array
    {
        $result = ['polled' => 0, 'applied' => 0, 'failed' => 0, 'redispatched' => 0];
        $issuers = $this->settings->all()->filter(static fn (EbillSetting $issuer): bool => $issuer->isReadyToTransmit())->values();

        if ($issuers->isEmpty()) {
            return $result;
        }

        // The delivery job resolves the issuer of the transmission itself: the lost jobs are sent again once per poll.
        foreach ($this->transmissions->staleQueued((int) config('swiss_ebill.poll_stale_after_minutes', 15)) as $queued) {
            if ($queued->biller_profile_id !== null) {
                // A transmission of a multi-biller profile (Mod 351) is delivered and polled with the credentials of its own biller.
                continue;
            }

            TransmitEbillJob::dispatch($queued->id, (string) $queued->tenant_id);
            $result['redispatched']++;
        }

        $defaultId = (string) ($this->settings->current()?->getKey() ?? '');

        foreach ($issuers as $setting) {
            $this->pollIssuer($setting, (string) $setting->getKey() === $defaultId, $result);
        }

        return $result;
    }

    /**
     * @param  array{polled: int, applied: int, failed: int, redispatched: int}  $result
     */
    private function pollIssuer(EbillSetting $setting, bool $isDefault, array &$result): void
    {
        $gateway = $this->gateways->for($setting);

        foreach ($this->transmissions->inFlight() as $transmission) {
            if ($transmission->biller_profile_id !== null) {
                continue;
            }

            $owner = $transmission->issuer_setting_id;

            if ($owner === null ? ! $isDefault : (string) $owner !== (string) $setting->getKey()) {
                continue;
            }

            $result['polled']++;

            try {
                $notifications = $gateway->fetchStatus($setting, (string) $transmission->six_transaction_id);
            } catch (EbillGatewayException) {
                $result['failed']++;

                continue;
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
    }
}
