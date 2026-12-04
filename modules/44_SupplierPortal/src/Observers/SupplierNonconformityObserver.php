<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Observers;

use Illuminate\Contracts\Events\ShouldHandleEventsAfterCommit;
use Modules\Quality\Models\QmsNonconformity;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingRecalculationRequester;

/**
 * Incoming quality evidence: a non-conformity report (NCR) with the source "supplier" raised, changed, closed or deleted
 * recalculates the vendor rating of the supplier named by its contact. No change is made to the quality module.
 */
final class SupplierNonconformityObserver implements ShouldHandleEventsAfterCommit
{
    public function __construct(private readonly VendorRatingRecalculationRequester $requester) {}

    public function saved(QmsNonconformity $report): void
    {
        $this->request($report);
    }

    public function deleted(QmsNonconformity $report): void
    {
        $this->request($report);
    }

    private function request(QmsNonconformity $report): void
    {
        if ($report->source === 'supplier' && $report->contact_id !== null) {
            $this->requester->forContact((string) $report->tenant_id, (string) $report->contact_id);
        }
    }
}
