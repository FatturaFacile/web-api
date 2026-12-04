<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use Modules\QualityInspection\Application\Queries\GetSpcControlChartQuery;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Domain\Services\SpcCalculator;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiInspectionMeasurement;

/**
 * Handler of GetSpcControlChartQuery: the measurements of a quantitative parameter, one subgroup per completed inspection (lot), in
 * time order, with the X-bar / R control limits, the specification limits and the capability indices Cp and Cpk.
 */
final class SpcService
{
    /**
     * @return array<string, mixed>
     */
    public function chart(GetSpcControlChartQuery $query): array
    {
        $parameter = QiCheckParameter::query()->with('plan')->findOrFail($query->parameterId);

        if ($parameter->check_type !== CheckType::QUANTITATIVE_MEASUREMENT->value) {
            throw QualityInspectionException::because('parameter_not_quantitative');
        }

        $inspections = QiInspection::query()
            ->where('control_plan_id', $parameter->control_plan_id)
            ->where('status', InspectionStatus::COMPLETED->value)
            ->when($query->productId !== null, static fn ($builder) => $builder->where('product_id', $query->productId))
            ->when($query->from !== null, static fn ($builder) => $builder->whereDate('inspected_at', '>=', $query->from))
            ->when($query->to !== null, static fn ($builder) => $builder->whereDate('inspected_at', '<=', $query->to))
            ->orderByDesc('inspected_at')
            ->limit(max(1, min(500, $query->limit)))
            ->get()
            ->sortBy('inspected_at')
            ->values();

        $byInspection = QiInspectionMeasurement::query()
            ->where('parameter_id', $parameter->id)
            ->whereIn('inspection_id', $inspections->pluck('id')->all())
            ->whereNotNull('measured_value')
            ->get()
            ->groupBy('inspection_id');

        $subgroups = [];
        $meta = [];

        foreach ($inspections as $inspection) {
            $values = ($byInspection->get($inspection->id) ?? collect())->map(static fn (QiInspectionMeasurement $measurement): float => (float) $measurement->measured_value)->values()->all();

            if ($values === []) {
                continue;
            }

            $subgroups[] = ['key' => $inspection->id, 'values' => $values];
            $meta[$inspection->id] = ['number' => $inspection->number, 'lot_code' => $inspection->lot_code, 'inspected_at' => $inspection->inspected_at?->toIso8601String()];
        }

        $lsl = $parameter->lowerLimit();
        $usl = $parameter->upperLimit();
        $analysis = SpcCalculator::analyse($subgroups, $lsl, $usl);

        $analysis['points'] = array_map(static fn (array $point): array => array_merge($point, $meta[$point['key']] ?? [], [
            'mean' => round($point['mean'], 5),
            'range' => round($point['range'], 5),
        ]), $analysis['points']);

        return $analysis + [
            'parameter' => [
                'id' => $parameter->id,
                'name' => $parameter->name,
                'unit' => $parameter->unit,
                'nominal' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value,
                'lsl' => $lsl,
                'usl' => $usl,
                'control_plan_id' => $parameter->control_plan_id,
            ],
        ];
    }
}
