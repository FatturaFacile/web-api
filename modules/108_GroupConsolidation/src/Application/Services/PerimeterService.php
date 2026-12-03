<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * Consolidation perimeters of the active company (the holding that publishes the group statements).
 */
final class PerimeterService
{
    public function __construct(private readonly PerimeterGuard $guard, private readonly TenantContext $tenants) {}

    /**
     * @return LengthAwarePaginator<int, ConsPerimeter>
     */
    public function paginate(?string $status, ?int $fiscalYear, int $perPage): LengthAwarePaginator
    {
        return ConsPerimeter::query()
            ->withCount('nodes')
            ->when($status !== null && $status !== '', static fn ($query) => $query->where('status', $status))
            ->when($fiscalYear !== null, static fn ($query) => $query->where('fiscal_year', $fiscalYear))
            ->orderByDesc('fiscal_year')
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function find(string $id): ConsPerimeter
    {
        $perimeter = ConsPerimeter::query()->withCount('nodes')->whereKey($id)->first();

        if ($perimeter === null) {
            throw GroupConsolidationException::notFound('perimeter_not_found');
        }

        return $perimeter;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): ConsPerimeter
    {
        $this->assertPeriod($data);

        if (ConsPerimeter::query()->where('code', $data['code'])->exists()) {
            throw GroupConsolidationException::conflict('perimeter_code_taken');
        }

        return DB::transaction(function () use ($data, $userId): ConsPerimeter {
            $perimeter = ConsPerimeter::query()->create($data + [
                'tenant_id' => $this->tenants->getTenantId(),
                'holding_tenant_id' => $this->tenants->getTenantId(),
                'status' => PerimeterStatus::Draft->value,
                'created_by' => $userId,
            ]);

            $this->guard->audit($perimeter, 'perimeter_created', ['code' => $perimeter->code], $userId);

            return $this->find((string) $perimeter->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): ConsPerimeter
    {
        $perimeter = $this->guard->find($id);
        $this->guard->assertEditable($perimeter);

        $this->assertPeriod($data + ['period_start' => $perimeter->period_start->toDateString(), 'period_end' => $perimeter->period_end->toDateString()]);

        if (isset($data['code']) && ConsPerimeter::query()->where('code', $data['code'])->whereKeyNot($perimeter->id)->exists()) {
            throw GroupConsolidationException::conflict('perimeter_code_taken');
        }

        DB::transaction(function () use ($perimeter, $data, $userId): void {
            $perimeter->update($data);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'perimeter_updated', array_keys($data), $userId);
        });

        return $this->find($id);
    }

    public function delete(string $id, ?string $userId): void
    {
        $perimeter = $this->guard->find($id);

        if ($perimeter->status === PerimeterStatus::Finalized) {
            throw GroupConsolidationException::conflict('perimeter_finalized');
        }

        $this->guard->audit($perimeter, 'perimeter_deleted', ['code' => $perimeter->code], $userId);
        $perimeter->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertPeriod(array $data): void
    {
        if (isset($data['period_start'], $data['period_end']) && (string) $data['period_end'] < (string) $data['period_start']) {
            throw GroupConsolidationException::unprocessable('period_invalid');
        }
    }
}
