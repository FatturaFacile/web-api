<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Domain\Contracts\TireBinGateway;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Models\BayProfile;

/**
 * Sets a company up for the vertical (idempotent): the three default bays (mechanic, alignment, tire change) as bays of the workshop module with their
 * profiles, and a sample tire rack zone in the default warehouse. The names come from the API dictionary in the language of the company.
 */
final readonly class ProvisioningService
{
    /** code => [type, colour, capacity] */
    private const array DEFAULT_BAYS = [
        'MECH' => [BayType::MECHANIC, '#2563eb', 1],
        'ALIGN' => [BayType::ALIGNMENT, '#7c3aed', 1],
        'TIRE' => [BayType::TIRE_CHANGE, '#059669', 2],
    ];

    public function __construct(private WorkshopBayGateway $bays, private TireBinGateway $bins, private CompanyContext $company)
    {
    }

    /**
     * @return array{bays_created: int, bins_created: int}
     */
    public function provision(): array
    {
        $language = $this->company->language();
        $existing = [];

        foreach ($this->bays->bays() as $bay) {
            $existing[$bay['code']] = $bay;
        }

        $createdBays = 0;
        $order = 0;

        foreach (self::DEFAULT_BAYS as $code => [$type, $color, $capacity]) {
            $order++;
            $bay = $existing[$code] ?? null;

            if ($bay === null) {
                $bay = $this->bays->create($code, (string) __('workshop_tire_shop.defaults.bay.'.$type->value, [], $language));
                $createdBays++;
            }

            if (! BayProfile::query()->where('bay_id', $bay['id'])->exists()) {
                $profile = new BayProfile;
                $profile->fill(['bay_id' => $bay['id'], 'bay_type' => $type->value, 'capacity' => $capacity, 'color' => $color, 'sort_order' => $order]);
                $profile->save();
            }
        }

        return ['bays_created' => $createdBays, 'bins_created' => $this->bins->provisionRack('TIRE', 2, 3, 3, 4)];
    }
}
