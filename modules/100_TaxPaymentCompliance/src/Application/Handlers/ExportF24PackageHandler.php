<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\ExportF24PackageCommand;
use Modules\TaxPaymentCompliance\Application\Services\F24ExportService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/** Handles ExportF24PackageCommand. */
final readonly class ExportF24PackageHandler
{
    public function __construct(
        private F24ExportService $service,
    ) {}

    public function handle(ExportF24PackageCommand $command): ItalianF24TaxDelegation
    {
        return $this->service->export($command->f24Id, $command->locale);
    }
}
