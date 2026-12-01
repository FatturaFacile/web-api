<?php

declare(strict_types=1);

namespace Database\Seeders\Data;

/**
 * Global reference tariffs of the packaging module (Mod 151): the CONAI environmental contribution by material (EUR per ton) and the Swiss advance recycling
 * fees of SWICO, SENS, INOBAT and VetroSwiss / PRS (CHF). REFERENCE VALUES taken as a starting point: the consortia revise their lists every year, so the amounts
 * must be checked against the CONAI circular and the SWICO / SENS / INOBAT / VetroSwiss tariff lists in force before they are relied on. A company overrides any of
 * them with its own version (tariff tables of the module); the periods are versions, so a document keeps the rate valid on its own date.
 */
final class PackagingTariffData
{
    public const string VALID_FROM = '2025-01-01';

    /**
     * @return list<array<string, mixed>>
     */
    public static function rows(): array
    {
        $rows = [];

        // CONAI: EUR per ton of packaging.
        foreach ([
            ['STEEL', 'STEEL', '3.00'],
            ['ALUMINUM', 'ALUMINUM', '3.00'],
            ['PAPER', 'PAPER', '20.00'],
            ['WOOD', 'WOOD', '8.00'],
            ['PLASTIC_A1', 'PLASTIC_A1', '150.00'],
            ['PLASTIC_A2', 'PLASTIC_A2', '175.00'],
            ['PLASTIC_B1', 'PLASTIC_B1', '208.00'],
            ['PLASTIC_B2', 'PLASTIC_B2', '436.00'],
            ['PLASTIC_C', 'PLASTIC_C', '546.00'],
            ['GLASS', 'GLASS', '24.00'],
            ['COMPOSITE', 'COMPOSITE', '20.00'],
            ['BIOPLASTIC', 'BIOPLASTIC', '150.00'],
        ] as [$code, $material, $perTon]) {
            $rows[] = [
                'country_iso' => 'IT', 'scheme' => 'CONAI', 'tariff_code' => $code, 'material' => $material, 'basis' => 'WEIGHT',
                'rate_per_ton' => $perTon, 'rate_per_kg' => bcdiv($perTon, '1000', 6), 'rate_per_unit' => null, 'currency' => 'EUR',
                'valid_from' => self::VALID_FROM, 'valid_to' => null, 'label_key' => 'PKG.V.MATERIAL.'.$material,
            ];
        }

        // SWICO and SENS: CHF per unit by weight band / appliance category (the code on the product picks the band).
        foreach ([
            ['SWICO', 'SWICO_W1', '0.20'], ['SWICO', 'SWICO_W2', '0.80'], ['SWICO', 'SWICO_W3', '2.30'], ['SWICO', 'SWICO_W4', '4.50'], ['SWICO', 'SWICO_W5', '8.00'],
            ['SENS', 'SENS_SMALL', '0.50'], ['SENS', 'SENS_LIGHTING', '0.30'], ['SENS', 'SENS_LARGE', '4.00'], ['SENS', 'SENS_COOLING', '12.00'], ['SENS', 'SENS_PV', '3.50'],
            ['VETROSWISS', 'VETROSWISS_BOTTLE', '0.02'], ['VETROSWISS', 'VETROSWISS_LARGE', '0.04'], ['VETROSWISS', 'PRS_PET', '0.03'],
        ] as [$scheme, $code, $perUnit]) {
            $rows[] = [
                'country_iso' => 'CH', 'scheme' => $scheme, 'tariff_code' => $code, 'material' => null, 'basis' => 'UNIT',
                'rate_per_ton' => null, 'rate_per_kg' => null, 'rate_per_unit' => $perUnit, 'currency' => 'CHF',
                'valid_from' => self::VALID_FROM, 'valid_to' => null, 'label_key' => 'PKG.TARIFF.'.$code,
            ];
        }

        // INOBAT: CHF per kg of battery by category.
        foreach ([['INOBAT_PORTABLE', '3.00'], ['INOBAT_AUTOMOTIVE', '0.60'], ['INOBAT_INDUSTRIAL', '0.50'], ['INOBAT_LITHIUM', '4.50']] as [$code, $perKg]) {
            $rows[] = [
                'country_iso' => 'CH', 'scheme' => 'INOBAT', 'tariff_code' => $code, 'material' => null, 'basis' => 'WEIGHT',
                'rate_per_ton' => bcmul($perKg, '1000', 4), 'rate_per_kg' => bcadd($perKg, '0', 6), 'rate_per_unit' => null, 'currency' => 'CHF',
                'valid_from' => self::VALID_FROM, 'valid_to' => null, 'label_key' => 'PKG.TARIFF.'.$code,
            ];
        }

        return $rows;
    }
}
