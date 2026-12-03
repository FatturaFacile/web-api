<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\CalculateRavvedimentoOperosoCommand;
use Modules\TaxPaymentCompliance\Application\Services\RavvedimentoService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;

/** Handles CalculateRavvedimentoOperosoCommand. */
final readonly class CalculateRavvedimentoOperosoHandler
{
    public function __construct(
        private RavvedimentoService $service,
    ) {}

    public function handle(CalculateRavvedimentoOperosoCommand $command): RavvedimentoOperosoCalculation|ItalianF24TaxDelegation
    {
        if ($command->f24Id !== null) {
            return $this->service->applyToF24($command->f24Id, $command->input, $command->userId);
        }

        return $this->service->calculate($command->input, $command->userId);
    }
}
