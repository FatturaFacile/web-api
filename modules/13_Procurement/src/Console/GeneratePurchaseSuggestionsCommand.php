<?php

declare(strict_types=1);

namespace Modules\Procurement\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Procurement\Services\PurchaseSuggestionService;
use Throwable;

/**
 * Runs the reorder trigger now for every active company (or the one named by --tenant) that enabled automatic
 * purchase suggestions; one failing company does not stop the others.
 */
final class GeneratePurchaseSuggestionsCommand extends Command
{
    protected $signature = 'procurement:generate-purchase-suggestions {--tenant= : Only this tenant id}';

    protected $description = 'Generate purchase suggestions from reorder rules and demand forecasts, converting them to draft orders when enabled';

    public function handle(PurchaseSuggestionService $suggestions, TenantContext $context): int
    {
        $tenants = Tenant::query()->where('status', 'active')
            ->when($this->option('tenant'), fn ($query, $id) => $query->whereKey((string) $id))
            ->get();
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $result = $context->runWithTenant($tenant, fn (): array => $suggestions->runAutomated((string) $tenant->id));
                $this->line("{$tenant->id}: {$result['created']} suggestions, {$result['converted_orders']} draft orders");
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error("{$tenant->id}: {$exception->getMessage()}");
            }
        }

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
