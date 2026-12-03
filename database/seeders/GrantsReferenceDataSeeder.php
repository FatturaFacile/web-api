<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\GrantsInnovation\Models\LookupValue;

/**
 * Global reference data of the grants module (Mod 385): Innosuisse indicative hourly caps per role category (CHF), F24 tax codes of the credits,
 * academic research partners and the statutory clause that orders and invoices of every funding scheme must carry. The caps are indicative defaults the
 * company overrides with its own row (same kind and code) to match the Innosuisse guidelines in force. The rows have no company (visible to all) and
 * are replaced by kind and code, so the seeder is idempotent.
 */
final class GrantsReferenceDataSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $order = 0;

        foreach ([
            'senior_researcher' => 140, 'researcher' => 110, 'engineer' => 100, 'technician' => 80, 'project_manager' => 120,
        ] as $code => $cap) {
            $this->put('innosuisse_cap', $code, 'CH', 'GRANTS.CAP.'.$code, ['numeric_value' => $cap, 'currency' => 'CHF'], $order++);
        }

        foreach (['7072', '6936', '6938'] as $code) {
            $this->put('f24_tax_code', $code, 'IT', 'GRANTS.F24.'.$code, [], $order++);
        }

        foreach (['ETH', 'EPFL', 'SUPSI', 'ZHAW'] as $code) {
            $this->put('academic_partner', $code, 'CH', 'GRANTS.PARTNER.'.$code, [], $order++);
        }

        foreach ([
            'Transition50_IT' => ['IT', 'Bene agevolato ai sensi dell\'art. 38 D.L. 19/2024 (Piano Transizione 5.0)'],
            'Industria40_IT' => ['IT', 'Bene agevolato ai sensi dell\'art. 1, commi 1054-1058-ter, L. 178/2020 e L. 160/2019 (Industria 4.0)'],
            'RdTaxCredit_IT' => ['IT', 'Costo di ricerca e sviluppo agevolabile ai sensi dell\'art. 1, commi 198-209, L. 160/2019'],
            'RegionalGrant_CUP' => ['IT', 'Investimento agevolato ai sensi dell\'art. 2 D.L. 69/2013 (Nuova Sabatini)'],
            'Innosuisse_CH' => ['CH', 'Leistung im Rahmen des von Innosuisse geförderten Innovationsprojekts'],
            'SefriHorizon_CH' => ['CH', 'Leistung im Rahmen des vom SBFI im Programm Horizon Europe geförderten Projekts'],
        ] as $code => [$jurisdiction, $text]) {
            $this->put('statutory_clause', $code, $jurisdiction, 'GRANTS.CLAUSE.'.$code, ['text_value' => $text], $order++);
        }
    }

    /**
     * @param  array<string, mixed>  $values
     */
    private function put(string $kind, string $code, string $jurisdiction, string $labelKey, array $values, int $order): void
    {
        LookupValue::query()->updateOrCreate(
            ['tenant_id' => null, 'kind' => $kind, 'code' => $code],
            $values + ['jurisdiction' => $jurisdiction, 'label_key' => $labelKey, 'sort_order' => $order, 'is_active' => true],
        );
    }
}
