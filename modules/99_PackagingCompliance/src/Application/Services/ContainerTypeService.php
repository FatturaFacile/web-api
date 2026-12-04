<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * The master of the returnable containers (EPAL pallets, kegs, crates, cable drums, custom).
 */
final class ContainerTypeService
{
    /**
     * @param  array<string, mixed>  $filters  container_type, is_active, q
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return ReturnableContainerType::query()
            ->with('product')
            ->when(! empty($filters['container_type']), static fn (Builder $query) => $query->where('container_type', $filters['container_type']))
            ->when(isset($filters['is_active']), static fn (Builder $query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['q']), static function (Builder $query) use ($filters): void {
                $needle = '%'.strtolower((string) $filters['q']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(name) LIKE ?', [$needle]));
            })
            ->orderBy('code')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): ReturnableContainerType
    {
        return ReturnableContainerType::create($this->attributes($data) + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): ReturnableContainerType
    {
        $type = $this->find($id);
        $type->fill($this->attributes($data))->save();

        return $type->load('product');
    }

    public function delete(string $id): void
    {
        $type = $this->find($id);

        if (ReturnablePackagingLedgerEntry::query()->where('container_type_id', $id)->exists() || ProductPackagingSpec::query()->where('returnable_container_type_id', $id)->exists()) {
            throw PackagingComplianceException::because('container_in_use');
        }

        $type->delete();
    }

    public function find(string $id): ReturnableContainerType
    {
        return ReturnableContainerType::query()->find($id) ?? throw PackagingComplianceException::because('container_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return [
            'code' => strtoupper(trim((string) $data['code'])),
            'container_type' => $data['container_type'],
            'name' => $data['name'],
            'product_id' => $data['product_id'] ?? null,
            'deposit_unit_value' => $data['deposit_unit_value'] ?? 0,
            'currency' => strtoupper((string) ($data['currency'] ?? 'EUR')),
            'max_return_days' => (int) ($data['max_return_days'] ?? 60),
            'is_active' => (bool) ($data['is_active'] ?? true),
        ];
    }
}
