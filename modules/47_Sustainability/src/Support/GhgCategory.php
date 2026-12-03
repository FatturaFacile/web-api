<?php

declare(strict_types=1);

namespace Modules\Sustainability\Support;

/**
 * Names of the GHG Protocol scopes and reporting categories as the ESG cockpit and the disclosure reports use them, and the
 * default calculation method of an activity. The records keep the internal snake_case category of the activity catalog; this
 * class only translates it for the API contract, so no second copy of the category is stored.
 */
final class GhgCategory
{
    public const string Scope1 = 'Scope1_Direct';

    public const string Scope2 = 'Scope2_IndirectEnergy';

    public const string Scope3 = 'Scope3_ValueChain';

    /** @var array<int, string> */
    public const array ScopeCodes = [1 => self::Scope1, 2 => self::Scope2, 3 => self::Scope3];

    /** @var array<string, string> */
    public const array Codes = [
        'stationary_combustion' => 'StationaryCombustion',
        'mobile_combustion' => 'MobileFleet',
        'purchased_electricity' => 'PurchasedElectricity',
        'purchased_goods_services' => 'PurchasedGoodsCat1',
        'upstream_transport' => 'FreightTransportCat4',
        'business_travel' => 'BusinessTravelCat6',
        'employee_commuting' => 'EmployeeCommutingCat7',
    ];

    public const string MethodActivityBased = 'ActivityBased';

    public const string MethodLocationBased = 'LocationBased';

    public const string MethodMarketBased = 'MarketBased';

    public const string MethodSpendBased = 'SpendBased';

    public const string MethodDistanceBased = 'DistanceBased';

    /** @var list<string> */
    public const array Methods = [
        self::MethodActivityBased,
        self::MethodLocationBased,
        self::MethodMarketBased,
        self::MethodSpendBased,
        self::MethodDistanceBased,
    ];

    public static function codeOf(string $category): string
    {
        return self::Codes[$category] ?? str_replace(' ', '', ucwords(str_replace('_', ' ', $category)));
    }

    public static function scopeCodeOf(int $scope): string
    {
        return self::ScopeCodes[$scope] ?? self::Scope3;
    }

    /**
     * The calculation method an activity is measured with: Scope 2 energy is reported location-based by default, money is
     * spend-based, distances and tonne-kilometres are distance-based, everything else is activity-based.
     */
    public static function defaultMethod(string $activityType, string $unit): string
    {
        if (ActivityCatalog::scopeOf($activityType) === 2) {
            return self::MethodLocationBased;
        }

        return match ($unit) {
            'EUR', 'CHF' => self::MethodSpendBased,
            'km', 'tkm' => self::MethodDistanceBased,
            default => self::MethodActivityBased,
        };
    }
}
