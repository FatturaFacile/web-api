<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;

/**
 * Benchmark fixings (SARON, EURIBOR, TEGM). A new fixing triggers the recalculation of the future installments of the
 * floating loans that reference it.
 */
final readonly class ReferenceRateService
{
    public function __construct(private LoanScheduleService $schedules) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ReferenceInterestRate>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return ReferenceInterestRate::query()
            ->when(isset($filters['benchmark']), static fn ($query) => $query->where('benchmark', (string) $filters['benchmark']))
            ->when(isset($filters['from']), static fn ($query) => $query->whereDate('fixing_date', '>=', (string) $filters['from']))
            ->when(isset($filters['to']), static fn ($query) => $query->whereDate('fixing_date', '<=', (string) $filters['to']))
            ->orderByDesc('fixing_date')
            ->paginate($perPage);
    }

    /**
     * @param  list<array{benchmark: string, category?: string|null, fixing_date: string, rate_percent: string|int|float, source?: string|null}>  $rates
     * @return array{saved: int, recalculated_loans: int}
     */
    public function upsertMany(array $rates, ?string $userId): array
    {
        return DB::transaction(function () use ($rates, $userId): array {
            $benchmarks = [];
            foreach ($rates as $rate) {
                // Keyed by the company too: a company never rewrites the shared (global) fixings, it adds its own.
                ReferenceInterestRate::query()->updateOrCreate(
                    ['tenant_id' => app(TenantContext::class)->getTenantId(), 'benchmark' => $rate['benchmark'], 'category' => (string) ($rate['category'] ?? ''), 'fixing_date' => $rate['fixing_date']],
                    ['rate_percent' => (string) $rate['rate_percent'], 'source' => $rate['source'] ?? null, 'updated_by' => $userId, 'created_by' => $userId],
                );
                $benchmarks[$rate['benchmark']] = true;
            }

            return ['saved' => count($rates), 'recalculated_loans' => $this->recalculate(array_keys($benchmarks), $userId)];
        });
    }

    public function delete(string $id): void
    {
        // Shared (global) fixings are read-only for a company.
        ReferenceInterestRate::query()->whereNotNull('tenant_id')->findOrFail($id)->delete();
    }

    /**
     * Regenerates the future installments of the active floating loans of the given benchmarks.
     *
     * @param  list<string>  $benchmarks
     */
    public function recalculate(array $benchmarks, ?string $userId): int
    {
        $types = array_values(array_filter(
            InterestType::cases(),
            static fn (InterestType $type): bool => $type->benchmark() instanceof ReferenceBenchmark && in_array($type->benchmark()->value, $benchmarks, true),
        ));
        if ($types === []) {
            return 0;
        }

        $loans = FinancialLoanOrMortgage::query()
            ->whereIn('status', [LoanStatus::ACTIVE->value, LoanStatus::RENEGOTIATED->value])
            ->whereIn('interest_type', array_map(static fn (InterestType $type): string => $type->value, $types))
            ->whereNotNull('schedule_generated_at')
            ->get();
        foreach ($loans as $loan) {
            $this->schedules->generate($loan, $userId);
        }

        return $loans->count();
    }
}
