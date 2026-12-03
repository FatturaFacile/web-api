<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Listeners;

use Illuminate\Support\Facades\Log;
use Modules\PagoPaEbillHub\Application\Services\EbillFallbackExecutor;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Domain\Events\EbillRejected;
use Modules\SwissEbill\Models\EbillTransmission;
use Throwable;

/**
 * A debtor rejected an eBill of a biller profile: the invoice must still reach the customer, so the fallback channel of the biller runs at once.
 */
final class TriggerFallbackOnEbillRejected
{
    public function __construct(private readonly EbillFallbackExecutor $fallback) {}

    public function handle(EbillRejected $event): void
    {
        try {
            $transmission = EbillTransmission::withoutGlobalScopes()->find($event->transmissionId);

            if ($transmission === null || $transmission->biller_profile_id === null || $transmission->fallback_executed_at !== null) {
                return;
            }

            $profile = EbillBillerProfile::withoutGlobalScopes()->find($transmission->biller_profile_id);

            if ($profile === null) {
                return;
            }

            $this->fallback->execute($transmission, $profile, 'rejected');
        } catch (Throwable $e) {
            // The state change is already committed: a mail problem must not undo or hide it. The monitor offers the manual fallback.
            Log::warning('eBill hub fallback after rejection failed', ['transmission_id' => $event->transmissionId, 'error' => $e->getMessage()]);
        }
    }
}
