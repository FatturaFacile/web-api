<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Models\PackagingTariff;

/**
 * The historically versioned tariffs: the global reference rows are read-only, a company adds its own versions (or overrides) with a validity period.
 */
final class TariffService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters  country_iso, scheme, active_on, q
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return PackagingTariff::query()
            ->when(! empty($filters['country_iso']), static fn (Builder $query) => $query->where('country_iso', strtoupper((string) $filters['country_iso'])))
            ->when(! empty($filters['scheme']), static fn (Builder $query) => $query->where('scheme', $filters['scheme']))
            ->when(! empty($filters['active_on']), static fn (Builder $query) => $query
                ->whereDate('valid_from', '<=', $filters['active_on'])
                ->where(static fn (Builder $inner) => $inner->whereNull('valid_to')->orWhereDate('valid_to', '>=', $filters['active_on'])))
            ->when(! empty($filters['q']), static function (Builder $query) use ($filters): void {
                $needle = '%'.strtolower((string) $filters['q']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(tariff_code) LIKE ?', [$needle])->orWhereRaw('LOWER(COALESCE(custom_label, \'\')) LIKE ?', [$needle]));
            })
            ->orderBy('scheme')
            ->orderBy('tariff_code')
            ->orderByDesc('valid_from')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): PackagingTariff
    {
        $attributes = $this->attributes($data);
        $this->assertNoOverlap($attributes, null);

        return PackagingTariff::create($attributes + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): PackagingTariff
    {
        $tariff = $this->own($id);
        $attributes = $this->attributes($data);
        $this->assertNoOverlap($attributes, $id);
        $tariff->fill($attributes)->save();

        return $tariff;
    }

    public function delete(string $id): void
    {
        $this->own($id)->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $scheme = TariffScheme::from((string) $data['scheme']);
        $basis = TariffBasis::from((string) $data['basis']);
        $perTon = isset($data['rate_per_ton']) && $data['rate_per_ton'] !== '' ? Dec::of($data['rate_per_ton']) : null;
        $perKg = isset($data['rate_per_kg']) && $data['rate_per_kg'] !== '' ? Dec::of($data['rate_per_kg']) : null;
        $perUnit = isset($data['rate_per_unit']) && $data['rate_per_unit'] !== '' ? Dec::of($data['rate_per_unit']) : null;

        if ($basis === TariffBasis::Unit && $perUnit === null) {
            throw PackagingComplianceException::because('tariff_rate_required');
        }

        if ($basis === TariffBasis::Weight) {
            if ($perTon === null && $perKg === null) {
                throw PackagingComplianceException::because('tariff_rate_required');
            }

            $perKg ??= Dec::round(Dec::div((string) $perTon, '1000'), 6);
            $perTon ??= Dec::round(Dec::mul($perKg, '1000'), 4);
        }

        return [
            'country_iso' => $scheme->country(),
            'scheme' => $scheme->value,
            'tariff_code' => strtoupper(trim((string) $data['tariff_code'])),
            'material' => $data['material'] ?? null,
            'basis' => $basis->value,
            'rate_per_ton' => $perTon,
            'rate_per_kg' => $perKg,
            'rate_per_unit' => $perUnit,
            'currency' => strtoupper((string) $data['currency']),
            'valid_from' => $data['valid_from'],
            'valid_to' => $data['valid_to'] ?? null,
            'custom_label' => $data['custom_label'] ?? null,
            'label_key' => $data['label_key'] ?? null,
        ];
    }

    /**
     * A company has one version of a tariff at a time: its periods must not overlap.
     *
     * @param  array<string, mixed>  $attributes
     */
    private function assertNoOverlap(array $attributes, ?string $ignoreId): void
    {
        $tenantId = $this->tenantContext->getTenantId();

        $overlap = PackagingTariff::query()
            ->where('tenant_id', $tenantId)
            ->where('scheme', $attributes['scheme'])
            ->where('tariff_code', $attributes['tariff_code'])
            ->when($ignoreId !== null, static fn (Builder $query) => $query->whereKeyNot($ignoreId))
            ->where(static fn (Builder $query) => $query->whereNull('valid_to')->orWhereDate('valid_to', '>=', $attributes['valid_from']))
            ->when($attributes['valid_to'] !== null, static fn (Builder $query) => $query->whereDate('valid_from', '<=', $attributes['valid_to']))
            ->exists();

        if ($overlap) {
            throw PackagingComplianceException::because('tariff_overlap');
        }
    }

    private function own(string $id): PackagingTariff
    {
        $tariff = PackagingTariff::query()->find($id) ?? throw PackagingComplianceException::because('tariff_not_found', [], 404);

        if ($tariff->tenant_id === null) {
            throw PackagingComplianceException::because('tariff_global_readonly', [], 403);
        }

        return $tariff;
    }
}
