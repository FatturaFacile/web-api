<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\GenerateSwissTaxPain001Command;
use Modules\TaxPaymentCompliance\Application\Services\SwissPain001Service;
use Modules\TaxPaymentCompliance\Models\Pain001Export;

/** Handles GenerateSwissTaxPain001Command. */
final readonly class GenerateSwissTaxPain001Handler
{
    public function __construct(
        private SwissPain001Service $service,
    ) {}

    public function handle(GenerateSwissTaxPain001Command $command): Pain001Export
    {
        return $this->service->generate($command->scheduleId, $command->installmentIds, $command->executionDate, $command->version, $command->userId, $command->locale);
    }
}
