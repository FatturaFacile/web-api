<?php

declare(strict_types=1);

namespace Modules\Inventory\Jobs;

use Carbon\CarbonImmutable;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\Inventory\Services\ExpiringLotAlertService;

/**
 * Daily check (Mod 054): notifies the warehouse managers of lots that reached a new alert stage. Each lot is announced
 * once per stage.
 */
final class CheckExpiringLotsAlertJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public function __construct(
        public readonly ?string $tenantId = null,
        public readonly ?string $asOfDate = null
    ) {
        $this->afterCommit();
    }

    public function handle(ExpiringLotAlertService $alerts): void
    {
        $alerts->run($this->tenantId, $this->asOfDate === null ? null : CarbonImmutable::parse($this->asOfDate));
    }
}
