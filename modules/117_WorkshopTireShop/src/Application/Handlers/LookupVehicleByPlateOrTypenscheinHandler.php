<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Modules\WorkshopTireShop\Application\Queries\LookupVehicleByPlateOrTypenscheinQuery;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\LookupKeyType;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;
use Modules\WorkshopTireShop\Infrastructure\Connectors\ConnectorRegistry;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\VehicleLookupCache;

/**
 * Vehicle lookup by license plate, VIN or Typenschein: the local cache first, then the registry connectors in the configured order (the selected provider,
 * then the built-in one), then the parts catalogue for the homologated tire sizes. The answer says where it came from and whether the vehicle is already in
 * the registry of the company.
 */
final readonly class LookupVehicleByPlateOrTypenscheinHandler
{
    public function __construct(
        private ConnectorRegistry $connectors,
        private RegulatoryStrategyResolver $resolver,
        private CompanyContext $company,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{found: bool, key: array{type: string, value: string}, from_cache: bool, source: string|null, vehicle: array<string, mixed>|null, existing_vehicle_id: string|null, type_approval: array<string, mixed>|null}
     */
    public function handle(LookupVehicleByPlateOrTypenscheinQuery $query): array
    {
        $key = LookupKey::from($query->query, $query->type !== null ? LookupKeyType::from($query->type) : null);
        $result = ['found' => false, 'key' => ['type' => $key->type->value, 'value' => $key->value], 'from_cache' => false, 'source' => null, 'vehicle' => null, 'existing_vehicle_id' => null, 'type_approval' => null];

        $cached = $query->refresh ? null : VehicleLookupCache::query()->where('lookup_key', $key->cacheKey())->where('expires_at', '>', $this->clock->now())->first();
        $spec = $cached !== null ? VehicleSpec::fromArray($cached->payload) : $this->fromConnectors($key);

        if ($spec === null) {
            return $result;
        }

        if ($cached === null) {
            $this->remember($key, $spec);
        }

        $result['found'] = true;
        $result['from_cache'] = $cached !== null;
        $result['source'] = $spec->source;
        $result['vehicle'] = $spec->toArray();
        $result['existing_vehicle_id'] = $this->existing($spec, $key);

        if ($spec->typeApprovalCode !== null) {
            $result['type_approval'] = $this->resolver->forCountry($spec->countryCode, $this->company->country())->parseTypeApproval($spec->typeApprovalCode)->toArray();
        }

        return $result;
    }

    private function fromConnectors(LookupKey $key): ?VehicleSpec
    {
        $spec = null;

        foreach ($this->connectors->registryChain() as $connector) {
            $spec = $connector->lookup($key);

            if ($spec !== null) {
                break;
            }
        }

        if ($spec === null) {
            return null;
        }

        if ($spec->approvedTireSizes === []) {
            foreach ($this->connectors->partsChain() as $catalog) {
                $sizes = $catalog->approvedTireSizes($spec);

                if ($sizes !== []) {
                    return $spec->withTireSizes($sizes);
                }
            }
        }

        return $spec;
    }

    private function remember(LookupKey $key, VehicleSpec $spec): void
    {
        $ttl = max(1, (int) config('workshop_tire_shop.connectors.registry.cache_ttl_days', 30));

        VehicleLookupCache::withTrashed()->where('lookup_key', $key->cacheKey())->forceDelete();
        VehicleLookupCache::query()->create([
            'lookup_key' => $key->cacheKey(), 'key_type' => $key->type->value, 'payload' => $spec->toArray(), 'source' => $spec->source,
            'expires_at' => $this->clock->now()->addDays($ttl),
        ]);
    }

    private function existing(VehicleSpec $spec, LookupKey $key): ?string
    {
        $plate = $spec->licensePlate !== null ? LookupKey::normalize($spec->licensePlate) : ($key->type === LookupKeyType::PLATE ? $key->value : null);
        $vin = $spec->vinNumber !== null ? LookupKey::normalize($spec->vinNumber) : null;

        if ($plate === null && $vin === null) {
            return null;
        }

        $vehicle = Vehicle::query()
            ->where(static function ($query) use ($plate, $vin): void {
                if ($plate !== null) {
                    $query->where('license_plate', $plate);
                }

                if ($vin !== null) {
                    $query->orWhere('vin_number', $vin);
                }
            })
            ->first();

        return $vehicle === null ? null : (string) $vehicle->id;
    }
}
