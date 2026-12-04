<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Support\GhgCategory;
use Ramsey\Uuid\Uuid;

/**
 * Imports the metadata an OCR read of a utility bill produces (consumption, billing period, POD or PDR meter, green tariff and
 * guarantee-of-origin flags, OCR confidence) as a traceable emission entry. The bill is dated at the end of its billing period.
 * Importing the same bill again replaces its unverified entry; a verified entry is never replaced.
 */
final readonly class UtilityBillImportService
{
    /** Below this OCR confidence (percent) the entry is flagged as estimated data. */
    private const int ConfidenceThreshold = 85;

    /** @var array<string, array{type: string, units: array<string, array{unit: string}>}> */
    private const array Energies = [
        'electricity' => ['type' => 'electricity_grid', 'units' => ['kWh' => ['unit' => 'kWh']]],
        'natural_gas' => ['type' => 'natural_gas', 'units' => ['Smc' => ['unit' => 'm3'], 'kWh' => ['unit' => 'kWh']]],
        'district_heating' => ['type' => 'district_heating', 'units' => ['kWh' => ['unit' => 'kWh']]],
        'heating_oil' => ['type' => 'heating_oil', 'units' => ['l' => ['unit' => 'l']]],
        'lpg' => ['type' => 'lpg_heating', 'units' => ['kg' => ['unit' => 'kg'], 'l' => ['unit' => 'l']]],
    ];

    public function __construct(
        private ActivityDataService $activities,
        private ReportingPeriodService $periods,
        private SustainabilityLedger $ledger,
    ) {}

    /**
     * @param  array<string, mixed>  $data  see UtilityBillImportRequest
     * @return list<EsgActivityRecord>
     */
    public function import(EsgReportingPeriod $period, array $data, ?string $actorId): array
    {
        $this->periods->assertRecalculable($period);

        $energy = self::Energies[(string) $data['energy_type']];
        $unit = $energy['units'][(string) $data['unit']]['unit'] ?? null;

        if ($unit === null) {
            throw ValidationException::withMessages(['unit' => [__('sustainability_errors.utility_bill.unsupported_unit', ['unit' => $data['unit'], 'energy' => $data['energy_type']])]]);
        }

        $end = (string) $data['billing_period_end'];

        if ($end < $period->starts_on->toDateString() || $end > $period->ends_on->toDateString()) {
            throw ValidationException::withMessages(['billing_period_end' => [__('sustainability_errors.utility_bill.outside_period', ['name' => $period->name])]]);
        }

        $tenantId = (string) $period->tenant_id;
        $sourceId = (string) ($data['document_id'] ?? $this->derivedId($tenantId, $data));
        $isElectricity = $energy['type'] === 'electricity_grid' || $energy['type'] === 'district_heating';
        $renewable = $isElectricity && (! empty($data['green_tariff']) || ! empty($data['guarantee_of_origin']));
        $supplierFactor = $isElectricity && isset($data['supplier_emission_factor']) ? (string) $data['supplier_emission_factor'] : null;
        $confidence = isset($data['ocr_confidence']) ? (string) $data['ocr_confidence'] : null;

        return DB::transaction(function () use ($period, $data, $energy, $unit, $end, $tenantId, $sourceId, $isElectricity, $renewable, $supplierFactor, $confidence, $actorId): array {
            $this->replaceExisting($tenantId, $sourceId, (string) $data['energy_type']);

            $record = $this->activities->create($tenantId, [
                'activity_type' => $energy['type'],
                'activity_date' => $end,
                'quantity' => (string) $data['quantity'],
                'unit' => $unit,
                'region' => $data['region'] ?? $this->regionOf($tenantId),
                'data_quality' => $confidence !== null && (float) $confidence < self::ConfidenceThreshold ? 'estimated' : 'measured',
                'site' => null,
                'reference' => $data['meter_id'] ?? null,
                'source_type' => 'utility_bill',
                'source_id' => $sourceId,
                'source_document_number' => $data['document_number'] ?? null,
                'source_document_date' => $end,
                'origin' => EsgActivityRecord::OriginOcr,
                'reporting_period_id' => $period->id,
                'calculation_method' => $renewable || $supplierFactor !== null ? GhgCategory::MethodMarketBased : ($isElectricity ? GhgCategory::MethodLocationBased : GhgCategory::MethodActivityBased),
                'renewable_certificate' => $renewable,
                'market_factor' => $supplierFactor,
                'audit_trail_metadata' => [
                    'supplier_name' => (string) $data['supplier_name'],
                    'document_id' => $data['document_id'] ?? null,
                    'document_number' => $data['document_number'] ?? null,
                    'meter_id' => $data['meter_id'] ?? null,
                    'meter_type' => $energy['type'] === 'electricity_grid' ? 'POD' : ($energy['type'] === 'natural_gas' ? 'PDR' : null),
                    'billing_period_start' => (string) $data['billing_period_start'],
                    'billing_period_end' => $end,
                    'green_tariff' => ! empty($data['green_tariff']),
                    'guarantee_of_origin' => ! empty($data['guarantee_of_origin']),
                    'ocr_confidence' => $confidence,
                    'billed_quantity' => (string) $data['quantity'],
                    'billed_unit' => (string) $data['unit'],
                    'energy_type' => (string) $data['energy_type'],
                ],
            ], $actorId);

            $this->ledger->record('ESG_UTILITY_BILL_IMPORTED', $record, ['reporting_period_id' => $period->id, 'energy_type' => $data['energy_type'], 'co2e_kg' => $record->co2e_kg]);

            return [$record->refresh()];
        });
    }

    private function replaceExisting(string $tenantId, string $sourceId, string $energyType): void
    {
        $existing = EsgActivityRecord::query()
            ->where('tenant_id', $tenantId)
            ->where('source_type', 'utility_bill')
            ->where('source_id', $sourceId)
            ->get()
            ->filter(static fn (EsgActivityRecord $record): bool => ($record->audit_trail_metadata['energy_type'] ?? null) === $energyType);

        foreach ($existing as $record) {
            if ($record->is_verified) {
                throw ValidationException::withMessages(['document_id' => [__('sustainability_errors.utility_bill.verified')]]);
            }

            $record->delete();
        }
    }

    /**
     * The same bill (supplier, number, meter, period, energy) always maps to the same source id, so a re-import replaces it.
     *
     * @param  array<string, mixed>  $data
     */
    private function derivedId(string $tenantId, array $data): string
    {
        return Uuid::uuid5(Uuid::NAMESPACE_URL, 'esg:utility_bill:'.implode('|', [
            $tenantId,
            $data['supplier_name'],
            $data['document_number'] ?? '',
            $data['meter_id'] ?? '',
            $data['billing_period_start'],
            $data['billing_period_end'],
            $data['energy_type'],
        ]))->toString();
    }

    private function regionOf(string $tenantId): string
    {
        $country = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('country'));

        return in_array($country, ['IT', 'CH'], true) ? $country : 'EU';
    }
}
