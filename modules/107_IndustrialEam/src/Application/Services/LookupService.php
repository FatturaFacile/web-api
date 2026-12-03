<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Models\Product;
use App\Models\User;
use App\Models\Warehouse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Pick lists of the screens (work centers, warehouses, suppliers, spare part items, users), read from the shared master data of the company.
 */
final class LookupService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return list<array{id: string, label: string}>
     */
    public function workCenters(): array
    {
        if (! Schema::hasTable('mfg_work_centers')) {
            return [];
        }

        return DB::table('mfg_work_centers')
            ->whereNull('deleted_at')
            ->where(fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $this->tenantContext->getTenantId()))
            ->orderBy('work_center_code')
            ->get(['id', 'work_center_code', 'name'])
            ->map(static fn (object $row): array => ['id' => (string) $row->id, 'label' => $row->work_center_code.' · '.$row->name])
            ->all();
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, string> work center id => label
     */
    public function workCenterNames(array $ids): array
    {
        $ids = array_values(array_unique(array_filter($ids)));

        if ($ids === [] || ! Schema::hasTable('mfg_work_centers')) {
            return [];
        }

        $names = [];

        foreach (DB::table('mfg_work_centers')->where('tenant_id', $this->tenantContext->getTenantId())->whereIn('id', $ids)->get(['id', 'work_center_code', 'name']) as $row) {
            $names[(string) $row->id] = $row->work_center_code.' · '.$row->name;
        }

        return $names;
    }

    /**
     * @return list<array{id: string, label: string}>
     */
    public function warehouses(): array
    {
        return Warehouse::query()->orderBy('name')->get(['id', 'name'])
            ->map(static fn (Warehouse $warehouse): array => ['id' => (string) $warehouse->id, 'label' => (string) $warehouse->name])
            ->all();
    }

    /**
     * @return list<array{id: string, label: string}>
     */
    public function suppliers(?string $search): array
    {
        return DB::table('suppliers')
            ->whereNull('deleted_at')
            ->where(fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $this->tenantContext->getTenantId()))
            ->when($search !== null && $search !== '', static fn ($query) => $query->whereRaw('LOWER(company_name) LIKE ?', ['%'.mb_strtolower((string) $search).'%']))
            ->orderBy('company_name')->limit(50)->get(['id', 'company_name'])
            ->map(static fn (object $row): array => ['id' => (string) $row->id, 'label' => (string) $row->company_name])
            ->all();
    }

    /**
     * Mail address of the contact of a supplier (an external vendor to dispatch a breakdown to); null when the supplier has none.
     */
    public function supplierEmail(?string $supplierId): ?string
    {
        if ($supplierId === null || ! Schema::hasColumn('contacts', 'email')) {
            return null;
        }

        $contactId = DB::table('suppliers')->where('tenant_id', $this->tenantContext->getTenantId())->where('id', $supplierId)->value('contact_id');
        $email = $contactId !== null ? DB::table('contacts')->where('tenant_id', $this->tenantContext->getTenantId())->where('id', $contactId)->value('email') : null;

        return is_string($email) && $email !== '' ? $email : null;
    }

    /**
     * @return list<array{id: string, label: string, sku: string, name: string, unit_cost: float}>
     */
    public function items(?string $search): array
    {
        $term = $search !== null && $search !== '' ? '%'.mb_strtolower($search).'%' : null;

        return Product::query()
            ->when($term !== null, static fn ($query) => $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(sku) LIKE ?', [$term])))
            ->orderBy('name')->limit(50)->get(['id', 'sku', 'name', 'cost_price'])
            ->map(static fn (Product $product): array => [
                'id' => (string) $product->id,
                'label' => $product->sku.' · '.$product->name,
                'sku' => (string) $product->sku,
                'name' => (string) $product->name,
                'unit_cost' => (float) $product->cost_price,
            ])
            ->all();
    }

    /**
     * @return list<array{id: string, label: string}>
     */
    public function users(): array
    {
        $users = $this->tenantContext->getTenant()?->users()->orderBy('users.name')->get(['users.id', 'users.name']) ?? collect();

        return $users->map(static fn (User $user): array => ['id' => (string) $user->id, 'label' => (string) $user->name])->values()->all();
    }

    /**
     * @param  list<string|null>  $ids
     * @return array<string, string> user id => name
     */
    public function userNames(array $ids): array
    {
        $ids = array_values(array_unique(array_filter($ids)));

        return $ids === [] ? [] : User::query()->whereIn('id', $ids)->pluck('name', 'id')->map(static fn (mixed $name): string => (string) $name)->all();
    }

    /**
     * @param  list<string|null>  $ids
     * @return array<string, string> supplier id => name
     */
    public function supplierNames(array $ids): array
    {
        $ids = array_values(array_unique(array_filter($ids)));

        return $ids === [] ? [] : DB::table('suppliers')->where('tenant_id', $this->tenantContext->getTenantId())->whereIn('id', $ids)->pluck('company_name', 'id')->map(static fn (mixed $name): string => (string) $name)->all();
    }
}
