<?php

declare(strict_types=1);

namespace Modules\Contracts\Listeners;

use Carbon\CarbonImmutable;
use Modules\Contracts\Events\ContractRenewedAndIndexedEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Services\ClmExternalModuleBridgeService;

/**
 * Propagates contract indexation adjustments to linked Mod 039 Subscriptions and Mod 049 Blanket POs.
 */
final class PropagateContractIndexationListener
{
    public function __construct(private readonly ClmExternalModuleBridgeService $bridge) {}

    public function handle(ContractRenewedAndIndexedEvent $event): void
    {
        $contract = ContractAgreement::withoutGlobalScopes()->find($event->contractId);

        if ($contract === null) {
            return;
        }

        $this->bridge->propagateIndexation(
            $contract,
            $event->appliedIndexationPercentage,
            CarbonImmutable::parse($event->effectiveDate),
        );
    }
}
