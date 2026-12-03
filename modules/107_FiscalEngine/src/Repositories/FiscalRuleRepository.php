<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Repositories;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\FiscalEngine\Contracts\FiscalRuleLookupInterface;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Reads and writes the temporal fiscal rule table. The tenant scope of the model already limits every query to the global rows
 * plus the rows of the active company.
 */
final class FiscalRuleRepository implements FiscalRuleLookupInterface
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    public function find(string $country, string $ruleType, string $code, CarbonInterface $on): ?FiscalRule
    {
        return $this->pick($this->candidates($country, $ruleType, $on)->where('code', $code));
    }

    public function forType(string $country, string $ruleType, CarbonInterface $on): array
    {
        $candidates = $this->candidates($country, $ruleType, $on);
        $rules = [];

        foreach ($candidates->pluck('code')->unique() as $code) {
            $rule = $this->pick($candidates->where('code', $code));

            if ($rule !== null) {
                $rules[(string) $code] = $rule;
            }
        }

        return $rules;
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return FiscalRule::query()
            ->when(isset($filters['country']), static fn ($q) => $q->where('country', strtoupper((string) $filters['country'])))
            ->when(isset($filters['rule_type']), static fn ($q) => $q->where('rule_type', (string) $filters['rule_type']))
            ->when(isset($filters['code']), static fn ($q) => $q->where('code', (string) $filters['code']))
            ->when(isset($filters['on']), static function ($q) use ($filters): void {
                $q->whereDate('valid_from', '<=', (string) $filters['on'])
                    ->where(static fn ($inner) => $inner->whereNull('valid_to')->orWhereDate('valid_to', '>=', (string) $filters['on']));
            })
            ->orderBy('country')->orderBy('rule_type')->orderBy('code')->orderByDesc('valid_from')
            ->paginate($perPage);
    }

    public function findOrFail(string $id): FiscalRule
    {
        return FiscalRule::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    public function create(array $attributes): FiscalRule
    {
        return FiscalRule::query()->create($attributes + ['tenant_id' => $this->tenantContext->getTenantId()]);
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    public function update(FiscalRule $rule, array $attributes): FiscalRule
    {
        $rule->fill($attributes)->save();

        return $rule;
    }

    public function delete(FiscalRule $rule): void
    {
        $rule->delete();
    }

    /**
     * Another row of the same company (or the same global scope) for the code whose validity period overlaps the given one.
     */
    public function overlaps(string $country, string $ruleType, string $code, string $from, ?string $to, ?string $ignoreId = null): bool
    {
        $tenantId = $this->tenantContext->getTenantId();

        return FiscalRule::query()
            ->where('country', strtoupper($country))
            ->where('rule_type', $ruleType)
            ->where('code', $code)
            ->where('is_active', true)
            ->when($tenantId === null, static fn ($q) => $q->whereNull('tenant_id'), static fn ($q) => $q->where('tenant_id', $tenantId))
            ->when($ignoreId !== null, static fn ($q) => $q->whereKeyNot($ignoreId))
            ->where(static fn ($q) => $q->whereNull('valid_to')->orWhereDate('valid_to', '>=', $from))
            ->when($to !== null, static fn ($q) => $q->whereDate('valid_from', '<=', (string) $to))
            ->exists();
    }

    /**
     * @return Collection<int, FiscalRule>
     */
    private function candidates(string $country, string $ruleType, CarbonInterface $on): Collection
    {
        $date = $on->toDateString();

        return FiscalRule::query()
            ->where('country', strtoupper($country))
            ->where('rule_type', $ruleType)
            ->where('is_active', true)
            ->whereDate('valid_from', '<=', $date)
            ->where(static fn ($q) => $q->whereNull('valid_to')->orWhereDate('valid_to', '>=', $date))
            ->get();
    }

    /**
     * The company row wins over the global one, then the row that started last.
     *
     * @param  \Illuminate\Support\Collection<int, FiscalRule>  $rules
     */
    private function pick(\Illuminate\Support\Collection $rules): ?FiscalRule
    {
        return $rules
            ->sortByDesc(static fn (FiscalRule $rule): string => ($rule->tenant_id === null ? '0' : '1').$rule->valid_from->toDateString())
            ->first();
    }
}
