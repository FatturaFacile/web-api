<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;
use Modules\WorkshopTireShop\Models\StorageTariff;

/**
 * Tariffs of the vertical: the storage fees of the tire hotel (the global reference rows and the ones of the company; the global ones are read only) and
 * the read only PFU (IT) and vRG (CH) regulatory tariff tables.
 */
final class StorageTariffService
{
    /**
     * @return Collection<int, StorageTariff>
     */
    public function storageTariffs(bool $onlyActive = false): Collection
    {
        return StorageTariff::query()->when($onlyActive, static fn ($query) => $query->where('is_active', true))->orderBy('season')->orderBy('code')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): StorageTariff
    {
        $code = strtoupper(trim((string) $data['code']));

        if (StorageTariff::query()->where('code', $code)->where('tenant_id', app(CompanyContext::class)->tenantId())->exists()) {
            throw WorkshopTireShopException::because('tariff_code_taken', ['code' => $code]);
        }

        $tariff = new StorageTariff;
        $tariff->fill($this->attributes($data) + ['code' => $code]);
        $tariff->save();

        return $tariff->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): StorageTariff
    {
        $tariff = StorageTariff::query()->findOrFail($id);

        if ($tariff->tenant_id === null) {
            throw WorkshopTireShopException::because('tariff_read_only', [], 403);
        }

        $tariff->fill($this->attributes($data));
        $tariff->save();

        return $tariff->refresh();
    }

    /**
     * @return Collection<int, PfuBracketRow>
     */
    public function pfuBrackets(): Collection
    {
        return PfuBracketRow::query()->orderBy('valid_from', 'desc')->orderBy('min_weight_kg')->get();
    }

    /**
     * @return Collection<int, ChDisposalTariffRow>
     */
    public function chDisposalTariffs(): Collection
    {
        return ChDisposalTariffRow::query()->orderBy('valid_from', 'desc')->orderBy('tire_category')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $attributes = [];

        foreach (['season', 'fee_amount', 'currency', 'per_months', 'vat_rate_key', 'is_active'] as $key) {
            if (array_key_exists($key, $data)) {
                $attributes[$key] = $data[$key];
            }
        }

        return $attributes;
    }
}
