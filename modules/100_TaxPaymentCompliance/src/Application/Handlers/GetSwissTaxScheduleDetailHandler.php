<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Queries\GetSwissTaxScheduleDetailQuery;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;

/** Handles GetSwissTaxScheduleDetailQuery. */
final readonly class GetSwissTaxScheduleDetailHandler
{
    public function __construct(
        private SwissTaxScheduleService $service,
    ) {}

    public function handle(GetSwissTaxScheduleDetailQuery $query): SwissTaxInstallmentSchedule
    {
        return $this->service->find($query->id);
    }
}
