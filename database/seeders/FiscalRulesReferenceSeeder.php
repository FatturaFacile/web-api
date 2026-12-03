<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Global statutory values of the shared fiscal engine (Mod 107), one row per country, rule type, code and validity period:
 * Swiss VAT rates and form boxes (2011-2017 8.0/2.5/3.8, 2018-2023 7.7/2.5/3.7, from 2024 8.1/2.6/3.8), Italian VAT rates, the Italian
 * stamp duty on invoices without VAT (EUR 2.00 above EUR 77.47), the Italian withholding of professional fees and the Swiss
 * Verrechnungssteuer (35%) with its declaration and refund deadlines. A new rate period is a new row: no code changes.
 * The rows have no company (visible to all, read-only). The seeder is idempotent: a row is found by country, type, code and start date.
 */
final class FiscalRulesReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach ($this->definitions() as $row) {
            $existing = FiscalRule::query()
                ->whereNull('tenant_id')
                ->where('country', $row['country'])
                ->where('rule_type', $row['rule_type'])
                ->where('code', $row['code'])
                ->whereDate('valid_from', $row['valid_from'])
                ->first();

            $attributes = [
                'value_decimal' => $row['decimal'] ?? null,
                'value' => $row['value'] ?? null,
                'valid_to' => $row['valid_to'] ?? null,
                'is_active' => true,
                'legal_reference' => $row['reference'] ?? null,
                'notes' => $row['notes'] ?? null,
            ];

            if ($existing === null) {
                FiscalRule::query()->create($attributes + [
                    'tenant_id' => null,
                    'country' => $row['country'],
                    'rule_type' => $row['rule_type'],
                    'code' => $row['code'],
                    'valid_from' => $row['valid_from'],
                ]);

                continue;
            }

            $existing->fill($attributes)->save();
        }
    }

    /**
     * @return list<array{country: string, rule_type: string, code: string, valid_from: string, valid_to?: string|null, decimal?: string|null, value?: array<string, mixed>|null, reference?: string, notes?: string}>
     */
    private function definitions(): array
    {
        return [
            ...$this->swissVatRates(),
            ...$this->swissVatBoxes(),
            ...$this->italianVatRates(),
            ...$this->italianStampDuty(),
            ...$this->withholding(),
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function swissVatRates(): array
    {
        $epochs = [
            ['from' => '2011-01-01', 'to' => '2017-12-31', 'standard' => '8.0', 'reduced' => '2.5', 'accommodation' => '3.8', 'reference' => 'MWSTG (AS 2009 5203), Steuersatz 8.0 / 2.5 / 3.8 bis 31.12.2017'],
            ['from' => '2018-01-01', 'to' => '2023-12-31', 'standard' => '7.7', 'reduced' => '2.5', 'accommodation' => '3.7', 'reference' => 'Art. 25 MWSTG, Steuersatz 7.7 / 2.5 / 3.7 vom 01.01.2018 bis 31.12.2023'],
            ['from' => '2024-01-01', 'to' => null, 'standard' => '8.1', 'reduced' => '2.6', 'accommodation' => '3.8', 'reference' => 'Art. 25 MWSTG (AHV 21), Steuersatz 8.1 / 2.6 / 3.8 ab 01.01.2024'],
        ];
        $rows = [];

        foreach ($epochs as $epoch) {
            foreach (['standard', 'reduced', 'accommodation'] as $code) {
                $rows[] = [
                    'country' => 'CH', 'rule_type' => FiscalRule::TypeVatRate, 'code' => $code, 'valid_from' => $epoch['from'], 'valid_to' => $epoch['to'],
                    'decimal' => $epoch[$code], 'reference' => $epoch['reference'],
                ];
            }
        }

        return $rows;
    }

    /**
     * The numbered boxes of the ESTV VAT return of every period (the Bezugsteuer and the two Saldosteuersatz rate lines follow the standard rate).
     * The boxes before 2018 follow the historic form and should be checked against the archived ESTV forms before they are used for a late filing.
     *
     * @return list<array<string, mixed>>
     */
    private function swissVatBoxes(): array
    {
        $epochs = [
            ['from' => '2011-01-01', 'to' => '2017-12-31', 'boxes' => ['standard' => '301', 'reduced' => '311', 'accommodation' => '341', 'bezugsteuer' => '381', 'sss1' => '321', 'sss2' => '331']],
            ['from' => '2018-01-01', 'to' => '2023-12-31', 'boxes' => ['standard' => '302', 'reduced' => '312', 'accommodation' => '342', 'bezugsteuer' => '382', 'sss1' => '322', 'sss2' => '332']],
            ['from' => '2024-01-01', 'to' => null, 'boxes' => ['standard' => '303', 'reduced' => '313', 'accommodation' => '343', 'bezugsteuer' => '383', 'sss1' => '323', 'sss2' => '333']],
        ];
        $rows = [];

        foreach ($epochs as $epoch) {
            foreach ($epoch['boxes'] as $code => $box) {
                $rows[] = [
                    'country' => 'CH', 'rule_type' => FiscalRule::TypeVatBox, 'code' => $code, 'valid_from' => $epoch['from'], 'valid_to' => $epoch['to'],
                    'value' => ['box' => $box], 'reference' => 'ESTV Formular 050 / 051 / 052 (Ziffern der MWST-Abrechnung)',
                ];
            }
        }

        return $rows;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function italianVatRates(): array
    {
        $rows = [];

        foreach (['standard' => '22.0', 'reduced' => '10.0', 'super_reduced' => '5.0', 'minimum' => '4.0'] as $code => $rate) {
            $rows[] = [
                'country' => 'IT', 'rule_type' => FiscalRule::TypeVatRate, 'code' => $code, 'valid_from' => '2013-10-01', 'valid_to' => null,
                'decimal' => $rate, 'reference' => 'DPR 633/1972, art. 16 e tabelle A e B',
            ];
        }

        return $rows;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function italianStampDuty(): array
    {
        return [
            [
                'country' => 'IT', 'rule_type' => FiscalRule::TypeStampDuty, 'code' => 'invoice_amount', 'valid_from' => '2014-01-01', 'valid_to' => null,
                'decimal' => '2.00', 'reference' => 'DPR 642/1972, tariffa parte I art. 13 c. 1: EUR 2,00 sulle fatture senza IVA',
            ],
            [
                'country' => 'IT', 'rule_type' => FiscalRule::TypeStampDuty, 'code' => 'invoice_threshold', 'valid_from' => '2014-01-01', 'valid_to' => null,
                'decimal' => '77.47', 'reference' => 'DPR 642/1972, tariffa parte I art. 13 nota 2: dovuta oltre EUR 77,47 (esattamente 77,47 non e soggetto)',
            ],
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function withholding(): array
    {
        return [
            [
                'country' => 'IT', 'rule_type' => FiscalRule::TypeWithholdingTax, 'code' => 'ritenuta_professionisti', 'valid_from' => '1998-01-01', 'valid_to' => null,
                'decimal' => '20.00', 'reference' => 'DPR 600/1973, art. 25: ritenuta d\'acconto del 20% sui compensi di lavoro autonomo',
            ],
            [
                'country' => 'CH', 'rule_type' => FiscalRule::TypeWithholdingTax, 'code' => 'verrechnungssteuer', 'valid_from' => '1976-01-01', 'valid_to' => null,
                'decimal' => '35.00', 'reference' => 'Art. 13 VStG: Verrechnungssteuer 35% auf Dividenden und anderen Kapitalertraegen',
            ],
            [
                'country' => 'CH', 'rule_type' => FiscalRule::TypeDeadline, 'code' => 'verrechnungssteuer_declaration_days', 'valid_from' => '1976-01-01', 'valid_to' => null,
                'decimal' => '30', 'reference' => 'Art. 16 VStG: Deklaration und Zahlung innerhalb von 30 Tagen nach Faelligkeit der steuerbaren Leistung',
            ],
            [
                'country' => 'CH', 'rule_type' => FiscalRule::TypeDeadline, 'code' => 'verrechnungssteuer_refund_years', 'valid_from' => '1976-01-01', 'valid_to' => null,
                'decimal' => '3', 'reference' => 'Art. 32 VStG: Rueckerstattungsanspruch erlischt drei Jahre nach Ende des Kalenderjahres der Faelligkeit der Leistung',
            ],
        ];
    }
}
