<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Commands\MarkTireSetPreparedForBayCommand;
use Modules\WorkshopTireShop\Application\Services\TireDepositService;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * The warehouse brought the picked set to the bay (picking_requested -> prepared_for_bay). Idempotent for a set that is already prepared.
 */
final readonly class MarkTireSetPreparedForBayHandler
{
    public function __construct(private TireDepositService $deposits)
    {
    }

    public function handle(MarkTireSetPreparedForBayCommand $command): TireDeposit
    {
        return $this->deposits->transition($command->depositId, DepositStatus::PREPARED_FOR_BAY, static function (TireDeposit $deposit, CarbonImmutable $now): void {
            $deposit->prepared_at = $now;
        }, true);
    }
}
