<?php

declare(strict_types=1);

namespace Modules\Contracts\Jobs;

use Carbon\CarbonImmutable;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\Contracts\Services\ClmDeadlineEscalationService;

/**
 * Daily Mod 098 CLM job: dispatches 90/60/30-day cancellation notice escalations via Mod 008,
 * processes evergreen auto-renewals/expirations, and marks overdue obligations.
 */
final class CheckContractDeadlinesAndObligationsJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public function __construct(public readonly string $tenantId)
    {
        $this->afterCommit();
    }

    public function handle(ClmDeadlineEscalationService $service): void
    {
        $service->run($this->tenantId, CarbonImmutable::today());
    }
}
