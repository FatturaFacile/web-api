<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\Transportation\Models\TmsZone;
use Modules\Transportation\Models\TmsZonePrefix;

/**
 * Global reference zones of the transportation module (Mod 237): a minimal set of postcode prefix ranges for CH, IT and DE (macro regions). Idempotent: a
 * zone is matched by country and code, a prefix by zone and prefix. The ranges are reference values to be refined with the carrier zone tables; a
 * company can add its own zones and prefixes, which win over these ones when they are at least as specific.
 */
final class TmsZoneReferenceSeeder extends GlobalDataSeeder
{
    /**
     * @var array<string, list<array{code: string, name: string, prefixes: list<string>}>>
     */
    private const array ZONES = [
        'CH' => [
            ['code' => 'CH-W', 'name' => 'Switzerland west', 'prefixes' => ['1', '2']],
            ['code' => 'CH-C', 'name' => 'Switzerland centre', 'prefixes' => ['3', '4', '5']],
            ['code' => 'CH-E', 'name' => 'Switzerland east and Ticino', 'prefixes' => ['6', '7', '8', '9']],
        ],
        'IT' => [
            ['code' => 'IT-N', 'name' => 'Italy north', 'prefixes' => ['1', '2', '3', '4']],
            ['code' => 'IT-C', 'name' => 'Italy centre', 'prefixes' => ['0', '5', '6']],
            ['code' => 'IT-S', 'name' => 'Italy south and islands', 'prefixes' => ['7', '8', '9']],
        ],
        'DE' => [
            ['code' => 'DE-N', 'name' => 'Germany north and east', 'prefixes' => ['0', '1', '2']],
            ['code' => 'DE-W', 'name' => 'Germany west', 'prefixes' => ['3', '4', '5']],
            ['code' => 'DE-S', 'name' => 'Germany south', 'prefixes' => ['6', '7', '8', '9']],
        ],
    ];

    protected function seedGlobalData(): void
    {
        foreach (self::ZONES as $country => $zones) {
            foreach ($zones as $definition) {
                $zone = TmsZone::query()->withoutGlobalScopes()->updateOrCreate(
                    ['tenant_id' => null, 'country' => $country, 'code' => $definition['code']],
                    ['name' => $definition['name'], 'is_active' => true],
                );

                foreach ($definition['prefixes'] as $prefix) {
                    TmsZonePrefix::query()->withoutGlobalScopes()->updateOrCreate(
                        ['tenant_id' => null, 'zone_id' => $zone->id, 'postcode_prefix' => $prefix],
                        ['country' => $country],
                    );
                }
            }
        }
    }
}
