<?php

declare(strict_types=1);

namespace Modules\Procurement\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\Procurement\Services\PurchaseSuggestionService;

/**
 * Daily reorder trigger of a company: purchase suggestions from the reorder rules and the demand forecast, converted
 * into draft purchase orders when the company enabled it.
 */
final class GeneratePurchaseSuggestionsJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public function __construct(
        public readonly string $tenantId,
    ) {
        $this->afterCommit();
    }

    public function handle(PurchaseSuggestionService $suggestions): void
    {
        $suggestions->runAutomated($this->tenantId);
    }
}
