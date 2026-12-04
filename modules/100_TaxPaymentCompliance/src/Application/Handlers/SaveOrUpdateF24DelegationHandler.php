<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\SaveOrUpdateF24DelegationCommand;
use Modules\TaxPaymentCompliance\Application\Services\F24DelegationService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/** Handles SaveOrUpdateF24DelegationCommand. */
final readonly class SaveOrUpdateF24DelegationHandler
{
    public function __construct(
        private F24DelegationService $service,
    ) {}

    public function handle(SaveOrUpdateF24DelegationCommand $command): ItalianF24TaxDelegation
    {
        return $command->id === null ? $this->service->create($command->data, $command->userId) : $this->service->update($command->id, $command->data);
    }
}
