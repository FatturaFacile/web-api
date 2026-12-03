<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\GenerateOrSyncSwissTaxScheduleCommand;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;

/** Handles GenerateOrSyncSwissTaxScheduleCommand. */
final readonly class GenerateOrSyncSwissTaxScheduleHandler
{
    public function __construct(
        private SwissTaxScheduleService $service,
    ) {}

    public function handle(GenerateOrSyncSwissTaxScheduleCommand $command): SwissTaxInstallmentSchedule
    {
        return $this->service->sync($command->input, $command->userId);
    }
}
