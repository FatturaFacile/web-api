<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Application\Dto\GatewaySubmission;
use Modules\SwissEbill\Application\Services\EbillTransmissionLifecycle;
use Modules\SwissEbill\Domain\Enums\EbillChannelType;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Exceptions\EbillGatewayException;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * Hands a queued transmission of a biller profile to the network with the credentials of that biller (the Mod 283 delivery service always uses the single
 * company setting). The stable idempotency key makes the network return the same receipt for a delivery whose answer was lost; a gateway refusal moves the
 * transmission to `failed_technical`, from where it can be dispatched again.
 */
final class EbillHubDeliveryService
{
    public function __construct(
        private readonly EbillGatewayFactory $gateways,
        private readonly EbillTransmissionLifecycle $lifecycle,
    ) {}

    /**
     * @throws HubException gateway_error (502) when the network could not be reached: the transmission stays queued for another attempt
     */
    public function deliver(EbillTransmission $transmission, EbillBillerProfile $profile): EbillTransmission
    {
        if ($transmission->status !== EbillTransmissionStatus::Queued) {
            return $transmission;
        }

        $setting = $profile->toGatewaySetting();
        $transmission->increment('attempt_count');
        $transmission->refresh();

        try {
            $receipt = $this->gateways->for($setting)->submit($setting, new GatewaySubmission(
                $transmission->idempotency_key,
                $transmission->biller_id,
                $transmission->recipient_id,
                $transmission->channel_type ?? EbillChannelType::B2cPrivate,
                (string) $transmission->invoice?->invoice_number,
                (string) $transmission->xml_payload,
                (string) $transmission->xml_sha256,
            ));
        } catch (EbillGatewayException $e) {
            if ($e->isTransient()) {
                throw HubException::because('gateway_error', ['reason' => $e->errorCode()], 502);
            }

            return $this->fail($transmission, $e->errorCode(), $e->getMessage());
        } catch (EbillException $e) {
            return $this->fail($transmission, $e->errorCode(), $e->getMessage());
        }

        return $this->lifecycle->transition(
            $transmission,
            EbillTransmissionStatus::Transmitted,
            EbillEventSource::System,
            ['six_transaction_id' => $receipt->sixTransactionId, 'submission_timestamp' => $receipt->submittedAt, 'next_retry_at' => null, 'error_code' => null, 'error_details' => null],
            ['six_transaction_id' => $receipt->sixTransactionId, 'attempt' => $transmission->attempt_count, 'biller_profile_id' => $profile->id],
            null,
            $receipt->submittedAt,
        );
    }

    private function fail(EbillTransmission $transmission, string $code, string $message): EbillTransmission
    {
        return $this->lifecycle->transition(
            $transmission,
            EbillTransmissionStatus::FailedTechnical,
            EbillEventSource::System,
            ['error_code' => mb_substr($code, 0, 80), 'error_details' => $message, 'next_retry_at' => null],
            ['error_code' => $code, 'attempt' => $transmission->attempt_count],
        );
    }
}
