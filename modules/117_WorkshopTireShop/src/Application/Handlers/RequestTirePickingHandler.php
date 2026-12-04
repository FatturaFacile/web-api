<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Commands\RequestTirePickingCommand;
use Modules\WorkshopTireShop\Application\Services\TireDepositService;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Asks for the picking of a stored set (checked_in -> picking_requested). Idempotent: a set whose picking is already requested or prepared is returned as
 * it is, so an appointment and a manual request never fight.
 */
final readonly class RequestTirePickingHandler
{
    public function __construct(private TireDepositService $deposits)
    {
    }

    public function handle(RequestTirePickingCommand $command): TireDeposit
    {
        if ($command->workOrderId !== null) {
            WorkOrder::query()->findOrFail($command->workOrderId);
        }

        $current = TireDeposit::query()->findOrFail($command->depositId);

        if (in_array($current->status, [DepositStatus::PICKING_REQUESTED, DepositStatus::PREPARED_FOR_BAY], true)) {
            return $current;
        }

        return $this->deposits->transition($command->depositId, DepositStatus::PICKING_REQUESTED, static function (TireDeposit $deposit, CarbonImmutable $now) use ($command): void {
            $deposit->picking_requested_at = $now;
            $deposit->picking_due_at = $command->dueAt;
            $deposit->picking_work_order_id = $command->workOrderId;
            $deposit->prepared_at = null;
        });
    }
}
