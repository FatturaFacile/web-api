<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Domain\Enums\AlertSeverity;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\Enums\CampaignKind;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\DispatchStatus;
use Modules\WorkshopTireShop\Domain\Enums\RimType;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Enums\ServiceEntryType;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;

/**
 * Catalogues of codes served with the dictionary: the values of every enumeration (their labels are the texts workshopTireShop.enum.<NAME>.<value>), the
 * status transitions, the inspection rules and the thresholds of the configuration.
 */
final class TireShopCatalog
{
    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        return [
            'enums' => [
                'season_type' => SeasonType::values(),
                'rim_type' => RimType::values(),
                'deposit_status' => DepositStatus::values(),
                'vehicle_class' => VehicleClass::values(),
                'country_code' => CountryCode::values(),
                'bay_type' => BayType::values(),
                'work_order_status' => WorkOrderStatus::values(),
                'campaign_kind' => CampaignKind::values(),
                'campaign_channel' => CampaignChannel::values(),
                'dispatch_status' => DispatchStatus::values(),
                'service_entry_type' => ServiceEntryType::values(),
                'tire_category' => TireCategory::values(),
                'alert_severity' => AlertSeverity::values(),
                'vat_regime' => VatRegime::values(),
            ],
            'wheel_positions' => array_map(static fn (WheelPosition $position): array => ['value' => $position->value, 'code' => $position->labelCode()], WheelPosition::cases()),
            'deposit_transitions' => $this->transitions(DepositStatus::cases()),
            'work_order_transitions' => $this->transitions(WorkOrderStatus::cases()),
            'inspection_rules' => (array) config('workshop_tire_shop.inspection'),
            'tread' => (array) config('workshop_tire_shop.tread'),
            'vat' => (array) config('workshop_tire_shop.vat'),
            'campaign_defaults' => [
                'inspection_windows' => (array) config('workshop_tire_shop.campaign.inspection_windows'),
                'season_windows' => (array) config('workshop_tire_shop.campaign.season_windows'),
                'season_switch' => (array) config('workshop_tire_shop.campaign.season_switch'),
                'channels' => (array) config('workshop_tire_shop.campaign.channels'),
            ],
            'booking' => (array) config('workshop_tire_shop.booking'),
            'label' => (array) config('workshop_tire_shop.label'),
        ];
    }

    /**
     * @param  list<DepositStatus|WorkOrderStatus>  $cases
     * @return array<string, list<string>>
     */
    private function transitions(array $cases): array
    {
        $map = [];

        foreach ($cases as $case) {
            $map[$case->value] = array_map(static fn (DepositStatus|WorkOrderStatus $target): string => $target->value, $case->allowedTransitions());
        }

        return $map;
    }
}
