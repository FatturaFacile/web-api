<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\RecordSwissTaxInstallmentPaymentCommand;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;

/** Handles RecordSwissTaxInstallmentPaymentCommand. */
final readonly class RecordSwissTaxInstallmentPaymentHandler
{
    public function __construct(
        private SwissTaxScheduleService $service,
    ) {}

    public function handle(RecordSwissTaxInstallmentPaymentCommand $command): SwissTaxInstallmentSchedule
    {
        return $this->service->recordPayment($command->scheduleId, $command->input);
    }
}
