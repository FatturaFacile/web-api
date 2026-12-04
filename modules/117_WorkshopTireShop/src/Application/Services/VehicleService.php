<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleFacts;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * The vehicle registry of the workshop: search, create, change, remove, and the next inspection date of every vehicle from the regulatory strategy of its
 * country (MFK 5-3-2 in Switzerland, revisione 4-2 in Italy).
 */
final class VehicleService
{
    private const array FILLABLE = [
        'customer_id', 'license_plate', 'vin_number', 'swiss_type_approval_code', 'country_code', 'vehicle_class', 'make', 'model', 'version', 'engine_code',
        'fuel_type', 'kw_power', 'first_registration_date', 'current_mileage_km', 'digital_service_book_notes',
    ];

    public function __construct(
        private readonly RegulatoryStrategyResolver $resolver,
        private readonly CompanyContext $company,
        private readonly Clock $clock,
    ) {
    }

    /**
     * @param  array<string, mixed>  $filters  q, customer_id, country_code, vehicle_class, inspection_due_before, inspection_due_within_days
     * @return LengthAwarePaginator<int, Vehicle>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = Vehicle::query()->with('customer');

        if (filled($filters['q'] ?? null)) {
            $term = '%'.mb_strtolower(trim((string) $filters['q'])).'%';
            $compact = '%'.mb_strtolower(LookupKey::normalize((string) $filters['q'])).'%';
            $query->where(static fn (Builder $inner) => $inner
                ->whereRaw('LOWER(license_plate) LIKE ?', [$compact])
                ->orWhereRaw('LOWER(vin_number) LIKE ?', [$term])
                ->orWhereRaw('LOWER(make) LIKE ?', [$term])
                ->orWhereRaw('LOWER(model) LIKE ?', [$term]));
        }

        foreach (['customer_id', 'country_code', 'vehicle_class'] as $column) {
            if (filled($filters[$column] ?? null)) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (filled($filters['inspection_due_before'] ?? null)) {
            $query->whereDate('next_inspection_due_date', '<=', (string) $filters['inspection_due_before']);
        }

        if (filled($filters['inspection_due_within_days'] ?? null)) {
            $query->whereDate('next_inspection_due_date', '<=', $this->clock->today()->addDays((int) $filters['inspection_due_within_days'])->toDateString());
        }

        return $query->orderBy('license_plate')->paginate($perPage);
    }

    public function find(string $id): Vehicle
    {
        return Vehicle::query()->with('customer')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): Vehicle
    {
        $attributes = $this->attributes($data, null);
        $plate = (string) $attributes['license_plate'];

        $trashed = Vehicle::withTrashed()->where('license_plate', $plate)->first();

        if ($trashed !== null && ! $trashed->trashed()) {
            throw WorkshopTireShopException::because('plate_taken', ['plate' => $plate]);
        }

        return DB::transaction(function () use ($trashed, $attributes, $data, $userId): Vehicle {
            $vehicle = $trashed ?? new Vehicle;

            if ($trashed !== null) {
                $trashed->restore();
            }

            $vehicle->fill($attributes);
            $vehicle->created_by ??= $userId;
            $vehicle->approved_tire_sizes_json = $this->tireSizes($data) ?? $vehicle->approved_tire_sizes_json;
            $this->applyInspection($vehicle, $data['next_inspection_due_date'] ?? null);
            $vehicle->save();

            return $vehicle->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): Vehicle
    {
        $vehicle = Vehicle::query()->findOrFail($id);
        $attributes = $this->attributes($data, $vehicle);

        if (isset($attributes['license_plate']) && $attributes['license_plate'] !== $vehicle->license_plate
            && Vehicle::query()->where('license_plate', $attributes['license_plate'])->whereKeyNot($vehicle->id)->exists()) {
            throw WorkshopTireShopException::because('plate_taken', ['plate' => $attributes['license_plate']]);
        }

        return DB::transaction(function () use ($vehicle, $attributes, $data): Vehicle {
            $vehicle->fill($attributes);

            if (array_key_exists('approved_tire_sizes', $data)) {
                $vehicle->approved_tire_sizes_json = $this->tireSizes($data);
            }

            $regulatoryChanged = $vehicle->isDirty(['first_registration_date', 'vehicle_class', 'country_code']);
            $explicit = $data['next_inspection_due_date'] ?? null;

            if ($explicit !== null || $regulatoryChanged || $vehicle->next_inspection_due_date === null) {
                $this->applyInspection($vehicle, $explicit);
            }

            $vehicle->save();

            return $vehicle->refresh();
        });
    }

    public function delete(string $id): void
    {
        Vehicle::query()->findOrFail($id)->delete();
    }

    /**
     * The inspection facts of the vehicle for the regulatory strategies.
     */
    public function facts(Vehicle $vehicle): VehicleFacts
    {
        return new VehicleFacts(
            $vehicle->vehicle_class,
            $vehicle->first_registration_date !== null ? CarbonImmutable::parse($vehicle->first_registration_date->toDateString()) : null,
        );
    }

    /**
     * The next inspection of the vehicle: the stored date while it is not past, otherwise the first date of the chain on or after today.
     */
    public function inspectionDue(Vehicle $vehicle): ?CarbonImmutable
    {
        $stored = $vehicle->next_inspection_due_date !== null ? CarbonImmutable::parse($vehicle->next_inspection_due_date->toDateString()) : null;

        if ($stored !== null && $stored->greaterThanOrEqualTo($this->clock->today())) {
            return $stored;
        }

        return $this->resolver->forInspection($vehicle->country_code->value, $this->company->country())->inspectionDue($this->facts($vehicle));
    }

    /**
     * Moves the stored inspection date of the vehicles whose date is past to the next date of their chain; returns how many were moved.
     */
    public function refreshStaleInspectionDates(): int
    {
        $moved = 0;
        $today = $this->clock->today();

        $stale = Vehicle::query()
            ->whereNotNull('first_registration_date')
            ->where(static fn (Builder $query) => $query->whereNull('next_inspection_due_date')->orWhereDate('next_inspection_due_date', '<', $today->toDateString()))
            ->get();

        foreach ($stale as $vehicle) {
            $this->applyInspection($vehicle, null);

            if ($vehicle->isDirty()) {
                $vehicle->save();
                $moved++;
            }
        }

        return $moved;
    }

    /**
     * Sets the next inspection date and rule of the vehicle: the explicit date of the user, otherwise the one of the regulatory chain.
     */
    private function applyInspection(Vehicle $vehicle, mixed $explicitDate): void
    {
        $strategy = $this->resolver->forInspection($vehicle->country_code->value, $this->company->country());
        $vehicle->next_inspection_rule = $strategy->inspectionRuleCode($vehicle->vehicle_class);

        if ($explicitDate !== null && $explicitDate !== '') {
            $vehicle->next_inspection_due_date = CarbonImmutable::parse((string) $explicitDate)->toDateString();

            return;
        }

        $due = $strategy->inspectionDue($this->facts($vehicle));
        $vehicle->next_inspection_due_date = $due?->toDateString();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data, ?Vehicle $existing): array
    {
        $attributes = Arr::only($data, self::FILLABLE);

        if (isset($attributes['license_plate'])) {
            $attributes['license_plate'] = LookupKey::normalize((string) $attributes['license_plate']);
        }

        if (isset($attributes['vin_number'])) {
            $attributes['vin_number'] = $attributes['vin_number'] === '' ? null : LookupKey::normalize((string) $attributes['vin_number']);
        }

        $plate = (string) ($attributes['license_plate'] ?? $existing?->license_plate ?? '');
        $attributes['country_code'] ??= $existing?->country_code->value ?? $this->plateCountry($plate);
        $attributes['vehicle_class'] ??= $existing?->vehicle_class->value ?? VehicleClass::PASSENGER->value;

        if (array_key_exists('swiss_type_approval_code', $attributes)) {
            $attributes['swiss_type_approval_code'] = $this->typeApproval($attributes['swiss_type_approval_code'], (string) $attributes['country_code']);
        }

        return $attributes;
    }

    private function typeApproval(mixed $raw, string $country): ?string
    {
        if ($raw === null || trim((string) $raw) === '') {
            return null;
        }

        $parsed = $this->resolver->forCountry($country, $this->company->country())->parseTypeApproval((string) $raw);

        if (! $parsed->valid) {
            throw WorkshopTireShopException::because('type_approval_invalid', ['issues' => implode(',', $parsed->issues)]);
        }

        return $parsed->normalized;
    }

    private function plateCountry(string $plate): string
    {
        return match (true) {
            LookupKey::isItalianPlate($plate) => CountryCode::IT->value,
            LookupKey::isSwissPlate($plate) => CountryCode::CH->value,
            default => $this->company->country(),
        };
    }

    /**
     * @param  array<string, mixed>  $data
     * @return list<string>|null
     */
    private function tireSizes(array $data): ?array
    {
        if (! array_key_exists('approved_tire_sizes', $data) || $data['approved_tire_sizes'] === null) {
            return null;
        }

        return array_values(array_unique(array_map(static fn (mixed $size): string => trim((string) $size), (array) $data['approved_tire_sizes'])));
    }
}
