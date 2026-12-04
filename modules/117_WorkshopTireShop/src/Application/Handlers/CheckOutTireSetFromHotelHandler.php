<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Commands\CheckOutTireSetFromHotelCommand;
use Modules\WorkshopTireShop\Application\Services\TireDepositService;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * The prepared set leaves the hotel (prepared_for_bay -> checked_out) and frees its bin. A set that was never prepared cannot be checked out: the status
 * machine refuses the transition.
 */
final readonly class CheckOutTireSetFromHotelHandler
{
    public function __construct(private TireDepositService $deposits)
    {
    }

    public function handle(CheckOutTireSetFromHotelCommand $command): TireDeposit
    {
        return $this->deposits->transition($command->depositId, DepositStatus::CHECKED_OUT, static function (TireDeposit $deposit, CarbonImmutable $now) use ($command): void {
            $deposit->checked_out_at = $now;

            if ($command->notes !== null && $command->notes !== '') {
                $deposit->notes = trim((string) $deposit->notes."\n".$command->notes);
            }
        });
    }
}
