<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\ReconcileF24QuietanzaCommand;
use Modules\TaxPaymentCompliance\Application\Services\F24ExportService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/** Handles ReconcileF24QuietanzaCommand. */
final readonly class ReconcileF24QuietanzaHandler
{
    public function __construct(
        private F24ExportService $service,
    ) {}

    public function handle(ReconcileF24QuietanzaCommand $command): ItalianF24TaxDelegation
    {
        return $this->service->reconcile($command->f24Id, ['protocol_number' => $command->protocolNumber, 'paid_on' => $command->paidOn], $command->receipt, $command->locale);
    }
}
