<?php

declare(strict_types=1);

namespace Modules\Sustainability\Support;

/**
 * Reference emission factors of the official databases the cockpit calculates with: BAFU/FOEN (Switzerland, KBOB and the
 * Swiss GHG inventory), ISPRA (Italy, national standard parameters and the electricity production/consumption mix),
 * DEFRA (conversion factors, EU/global scope) and Ecoinvent (spend and material proxies). Values are rounded reference
 * figures of the 2024 editions: the company replaces them with the current official edition (a new factor version keeps
 * every record on the exact factor it was computed with). The market-based column holds the residual mix of Scope 2.
 */
final class OfficialFactorLibrary
{
    public const string Bafu = 'BAFU_FOEN_CH';

    public const string Ispra = 'ISPRA_IT';

    public const string Defra = 'DEFRA';

    public const string Ecoinvent = 'Ecoinvent';

    /** @var list<string> */
    public const array Databases = [self::Bafu, self::Ispra, self::Defra, self::Ecoinvent];

    private const string Note = 'Reference value of the 2024 edition: verify against the current official edition before filing.';

    /**
     * @return list<array{code: string, name: string, type: string, unit: string, value: string, market: string|null, region: string, database: string, year: int, source: string, url: string}>
     */
    public static function entries(): array
    {
        $rows = [];

        foreach (self::definitions() as [$database, $region, $source, $url, $lines]) {
            foreach ($lines as [$slug, $name, $type, $unit, $value, $market]) {
                $rows[] = [
                    'code' => strtoupper(str_replace('_', '-', $database)).'-'.$region.'-'.$slug,
                    'name' => $name,
                    'type' => $type,
                    'unit' => $unit,
                    'value' => $value,
                    'market' => $market,
                    'region' => $region,
                    'database' => $database,
                    'year' => 2024,
                    'source' => $source,
                    'url' => $url,
                ];
            }
        }

        return $rows;
    }

    public static function note(): string
    {
        return self::Note;
    }

    /**
     * @return list<array{0: string, 1: string, 2: string, 3: string, 4: list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string|null}>}>
     */
    private static function definitions(): array
    {
        return [
            [self::Bafu, 'CH', 'BAFU/FOEN and KBOB life-cycle data 2024 (Swiss GHG inventory)', 'https://www.bafu.admin.ch/bafu/en/home/topics/climate/state/data.html', [
                ['ELEC', 'Swiss electricity, consumption mix', 'electricity_grid', 'kWh', '0.12800000', '0.41000000'],
                ['DISTRICT-HEAT', 'District heating (Fernwaerme), Swiss mix', 'district_heating', 'kWh', '0.09000000', '0.09000000'],
                ['GAS-KWH', 'Natural gas, stationary combustion', 'natural_gas', 'kWh', '0.20200000', null],
                ['GAS-M3', 'Natural gas, stationary combustion', 'natural_gas', 'm3', '2.08000000', null],
                ['HEATING-OIL', 'Heating oil EL, stationary combustion', 'heating_oil', 'l', '2.65000000', null],
                ['DIESEL', 'Diesel, mobile combustion', 'fuel_diesel', 'l', '2.62000000', null],
                ['PETROL', 'Petrol, mobile combustion', 'fuel_petrol', 'l', '2.32000000', null],
                ['CAR-KM', 'Business travel, average passenger car', 'business_travel_car', 'km', '0.19300000', null],
                ['RAIL-KM', 'Business travel, Swiss rail (SBB)', 'business_travel_rail', 'km', '0.00600000', null],
                ['FREIGHT-ROAD', 'Road freight, average lorry', 'freight_road', 'tkm', '0.14200000', null],
                ['GOODS-CHF', 'Purchased goods and services, spend-based', 'purchased_goods', 'CHF', '0.35000000', null],
            ]],
            [self::Ispra, 'IT', 'ISPRA national standard parameters and electricity mix 2024 (Italy)', 'https://www.isprambiente.gov.it/en/publications/reports', [
                ['ELEC', 'Italian electricity, consumption mix (location-based)', 'electricity_grid', 'kWh', '0.25900000', '0.46000000'],
                ['DISTRICT-HEAT', 'District heating, Italian mix', 'district_heating', 'kWh', '0.19000000', '0.19000000'],
                ['GAS-M3', 'Natural gas (Smc), stationary combustion', 'natural_gas', 'm3', '1.97500000', null],
                ['GAS-KWH', 'Natural gas (kWh), stationary combustion', 'natural_gas', 'kWh', '0.20500000', null],
                ['HEATING-OIL', 'Heating oil, stationary combustion', 'heating_oil', 'l', '2.68000000', null],
                ['LPG-HEATING-KG', 'LPG, stationary combustion', 'lpg_heating', 'kg', '3.02000000', null],
                ['DIESEL', 'Diesel, mobile combustion', 'fuel_diesel', 'l', '2.65000000', null],
                ['PETROL', 'Petrol, mobile combustion', 'fuel_petrol', 'l', '2.29000000', null],
                ['LPG', 'LPG (GPL), mobile combustion', 'fuel_lpg', 'l', '1.63000000', null],
                ['CNG', 'Compressed natural gas (metano), mobile combustion', 'fuel_cng', 'kg', '2.75000000', null],
                ['BIOFUEL', 'Biofuel blend, mobile combustion (fossil share)', 'fuel_biofuel', 'l', '0.45000000', null],
                ['CAR-KM', 'Business travel, average passenger car', 'business_travel_car', 'km', '0.17000000', null],
                ['RAIL-KM', 'Business travel, rail', 'business_travel_rail', 'km', '0.03600000', null],
                ['FREIGHT-ROAD', 'Road freight, average lorry', 'freight_road', 'tkm', '0.09600000', null],
                ['GOODS-EUR', 'Purchased goods and services, spend-based (NACE average)', 'purchased_goods', 'EUR', '0.38000000', null],
            ]],
            [self::Defra, 'EU', 'DEFRA/DESNZ greenhouse gas conversion factors 2024', 'https://www.gov.uk/government/collections/government-conversion-factors-for-company-reporting', [
                ['ELEC', 'Electricity, EU average', 'electricity_grid', 'kWh', '0.23000000', '0.45000000'],
                ['DISTRICT-HEAT', 'District heating, EU average', 'district_heating', 'kWh', '0.17000000', '0.17000000'],
                ['GAS-KWH', 'Natural gas, stationary combustion', 'natural_gas', 'kWh', '0.20400000', null],
                ['GAS-M3', 'Natural gas, stationary combustion', 'natural_gas', 'm3', '2.02000000', null],
                ['HEATING-OIL', 'Heating oil, stationary combustion', 'heating_oil', 'l', '2.54000000', null],
                ['LPG-HEATING-KG', 'LPG, stationary combustion', 'lpg_heating', 'kg', '2.94000000', null],
                ['DIESEL', 'Diesel, mobile combustion', 'fuel_diesel', 'l', '2.51000000', null],
                ['PETROL', 'Petrol, mobile combustion', 'fuel_petrol', 'l', '2.19000000', null],
                ['LPG', 'LPG, mobile combustion', 'fuel_lpg', 'l', '1.56000000', null],
                ['CNG', 'CNG, mobile combustion', 'fuel_cng', 'kg', '2.54000000', null],
                ['BIOFUEL', 'Biofuel blend, mobile combustion (fossil share)', 'fuel_biofuel', 'l', '0.24000000', null],
                ['CAR-KM', 'Business travel, average passenger car', 'business_travel_car', 'km', '0.17000000', null],
                ['AIR-SHORT-KM', 'Air travel, short and medium haul (with radiative forcing)', 'business_travel_air', 'km', '0.15300000', null],
                ['AIR-LONG-KM', 'Air travel, long haul (with radiative forcing)', 'business_travel_air_long', 'km', '0.19500000', null],
                ['RAIL-KM', 'Business travel, rail', 'business_travel_rail', 'km', '0.03500000', null],
                ['HOTEL-NIGHT', 'Hotel stay, per room night', 'business_travel_hotel', 'night', '12.30000000', null],
                ['COMMUTE-CAR', 'Employee commuting by car', 'employee_commuting_car', 'km', '0.17000000', null],
                ['COMMUTE-TRANSIT', 'Employee commuting by public transport', 'employee_commuting_transit', 'km', '0.06000000', null],
                ['FREIGHT-ROAD', 'Road freight, average lorry', 'freight_road', 'tkm', '0.09600000', null],
                ['FREIGHT-RAIL', 'Rail freight, average train', 'freight_rail', 'tkm', '0.02800000', null],
            ]],
            [self::Ecoinvent, 'GLOBAL', 'Ecoinvent v3.10 cut-off, spend and material proxies', 'https://ecoinvent.org/database/', [
                ['GOODS-EUR', 'Purchased goods and services, spend-based', 'purchased_goods', 'EUR', '0.40000000', null],
                ['GOODS-CHF', 'Purchased goods and services, spend-based', 'purchased_goods', 'CHF', '0.42000000', null],
                ['GOODS-KG', 'Purchased goods, weight-based average material', 'purchased_goods', 'kg', '1.90000000', null],
                ['WASTE-KG', 'Mixed waste treatment', 'waste', 'kg', '0.45000000', null],
                ['WATER-M3', 'Water supply and treatment', 'water', 'm3', '0.34400000', null],
                ['FREIGHT-SEA', 'Sea freight, container ship', 'freight_sea', 'tkm', '0.01600000', null],
                ['FREIGHT-AIR', 'Air freight', 'freight_air', 'tkm', '0.60000000', null],
                ['FREIGHT-ROAD', 'Road freight, average lorry', 'freight_road', 'tkm', '0.09600000', null],
                ['ELEC', 'Electricity, global average', 'electricity_grid', 'kWh', '0.48000000', '0.48000000'],
            ]],
        ];
    }
}
