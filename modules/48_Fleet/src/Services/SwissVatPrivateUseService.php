<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Illuminate\Support\Facades\DB;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\SwissVat\Models\SwissVatInputTaxAdjustment;
use Modules\SwissVat\Services\InputTaxAdjustmentService;

/**
 * Registers the VAT contained in the Swiss private share of the company vehicles (Eigenverbrauch) of a year as an input tax
 * adjustment of the Swiss VAT return (Mod 024, box 415). The adjustment is the sum of the VAT of the monthly results of the year; it is
 * created as a draft the first time and updated when the results change, until the VAT module applies it.
 */
final readonly class SwissVatPrivateUseService
{
    public function __construct(private InputTaxAdjustmentService $adjustments) {}

    /**
     * @return array{year: int, amount_chf: string, adjustment_id: string|null, status: string}
     */
    public function register(string $tenantId, int $year, ?string $userId): array
    {
        $results = FleetFringeBenefitResult::query()
            ->where('tenant_id', $tenantId)
            ->where('jurisdiction', 'CH')
            ->where('period', 'like', sprintf('%04d-%%', $year))
            ->where('vat_private_share', '>', 0)
            ->get();

        $total = '0';

        foreach ($results as $result) {
            $total = FleetDecimal::add($total, (string) $result->vat_private_share);
        }

        $total = FleetDecimal::round($total);
        $reference = 'fleet-private-use:'.$year;

        if (! FleetDecimal::isPositive($total)) {
            return ['year' => $year, 'amount_chf' => '0.00', 'adjustment_id' => null, 'status' => 'nothing_to_register'];
        }

        return DB::transaction(function () use ($tenantId, $year, $userId, $results, $total, $reference): array {
            $existing = SwissVatInputTaxAdjustment::query()->where('tenant_id', $tenantId)->where('reference_document', $reference)->first();
            $payload = [
                'adjustment_type' => 'autoconsumo',
                'effective_date' => sprintf('%04d-12-31', $year),
                'asset_category' => 'vehicle',
                'description' => 'Eigenverbrauch: Privatanteil Geschäftsfahrzeuge '.$year,
                'reference_document' => $reference,
                'adjustment_amount_chf' => $total,
                'notes' => 'Fleet module (Mod 110): VAT contained in the monthly private share (8.1/108.1 of the share), '.$results->count().' monthly result(s).',
            ];

            $adjustment = $existing === null
                ? $this->adjustments->create($tenantId, $userId, $payload)
                : $this->adjustments->update($tenantId, (string) $existing->id, $payload);

            FleetFringeBenefitResult::query()->whereIn('id', $results->pluck('id')->all())->update(['swiss_vat_adjustment_id' => $adjustment->id]);

            return ['year' => $year, 'amount_chf' => $total, 'adjustment_id' => (string) $adjustment->id, 'status' => $existing === null ? 'created' : 'updated'];
        });
    }
}
