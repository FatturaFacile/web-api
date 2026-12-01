<?php

declare(strict_types=1);

namespace Modules\Inventory\Jobs;

use Carbon\CarbonImmutable;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\Inventory\Services\ExpiredLotQuarantineService;

/**
 * Nightly sweep (Mod 054): moves the stock of lots past their expiry (or best-before) date to the scrap area, releases
 * the unpicked holds on it and marks the lots expired. Safe to run again: lots already handled are skipped.
 */
final class QuarantineExpiredLotsJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public function __construct(
        public readonly ?string $tenantId = null,
        public readonly ?string $asOfDate = null
    ) {
        $this->afterCommit();
    }

    public function handle(ExpiredLotQuarantineService $quarantine): void
    {
        $quarantine->sweep($this->tenantId, $this->asOfDate === null ? null : CarbonImmutable::parse($this->asOfDate));
    }
}
