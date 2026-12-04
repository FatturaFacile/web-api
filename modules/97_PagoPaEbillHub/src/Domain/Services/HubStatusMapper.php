<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Services;

use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * The lifecycle badge of the hub monitor, derived from the state machine of the eBill transmission (Mod 283) and the fallback data: a transmission whose
 * fallback ran is "fallback triggered" whatever its network status was.
 */
final class HubStatusMapper
{
    public static function of(EbillTransmission $transmission): HubTransmissionStatus
    {
        if ($transmission->fallback_executed_at !== null) {
            return HubTransmissionStatus::FallbackTriggered;
        }

        return match ($transmission->status) {
            EbillTransmissionStatus::Draft, EbillTransmissionStatus::Queued => HubTransmissionStatus::Queued,
            EbillTransmissionStatus::Transmitted => HubTransmissionStatus::Submitted,
            EbillTransmissionStatus::DeliveredToEbanking => $transmission->viewed_at !== null ? HubTransmissionStatus::Viewed : HubTransmissionStatus::DeliveredToEbanking,
            EbillTransmissionStatus::ApprovedByDebtor => HubTransmissionStatus::ApprovedForPayment,
            EbillTransmissionStatus::PaidReconciled => HubTransmissionStatus::Paid,
            EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::FailedTechnical, EbillTransmissionStatus::Cancelled => HubTransmissionStatus::Rejected,
        };
    }
}
