<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Services;

use Illuminate\Support\Collection;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Domain\Services\GuillotineCuttingSolver;
use Modules\CuttingOptimizer\Domain\Services\LinearCuttingSolver;
use Modules\CuttingOptimizer\Domain\Services\PolygonGeometry;
use Modules\CuttingOptimizer\Domain\Services\TrueShapeNestingSolver;
use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\SolveResult;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;
use Modules\CuttingOptimizer\Models\DemandItem;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * Turns a job into solver input (pieces and stock candidates: commercial stock first-class citizens, reusable remnants of the same material group
 * when the remnant priority is on) and runs the solver of the job type. Nothing is persisted here.
 */
final class CuttingPlanner
{
    public const int MAX_PIECES = 5000;

    public function __construct(
        private readonly LinearCuttingSolver $linear,
        private readonly GuillotineCuttingSolver $guillotine,
        private readonly TrueShapeNestingSolver $trueShape,
    ) {}

    /**
     * @param  Collection<int, DemandItem>  $items
     * @return array{result: SolveResult, pieces: list<Piece>, stocks: list<StockUnit>, params: CuttingParams}
     *
     * @throws CuttingException no_demand, too_many_pieces, no_stock, thickness_mismatch
     */
    public function plan(OptimizationJob $job, Collection $items, int $seed = 1): array
    {
        $params = CuttingParams::fromArray($job->solverParameters() + ['seed' => $seed]);
        $pieces = $this->pieces($job, $items);
        $stocks = $this->stocks($job);

        if (array_filter($stocks, static fn (StockUnit $s): bool => ! $s->isRemnant()) === [] && array_filter($stocks, static fn (StockUnit $s): bool => $s->isRemnant()) === []) {
            throw CuttingException::because('no_stock');
        }

        $result = match ($job->optimization_type) {
            OptimizationType::LINEAR_1D => $this->linear->solve($pieces, $stocks, $params),
            OptimizationType::GUILLOTINE_2D => $this->guillotine->solve($pieces, $stocks, $params),
            OptimizationType::TRUE_SHAPE_2D => $this->trueShape->solve($pieces, $stocks, $params),
        };

        return ['result' => $result, 'pieces' => $pieces, 'stocks' => $stocks, 'params' => $params];
    }

    /**
     * @param  Collection<int, DemandItem>  $items
     * @return list<Piece>
     */
    public function pieces(OptimizationJob $job, Collection $items): array
    {
        if ($items->isEmpty()) {
            throw CuttingException::because('no_demand');
        }

        if ($items->sum('quantity') > self::MAX_PIECES) {
            throw CuttingException::because('too_many_pieces', ['max' => self::MAX_PIECES]);
        }

        $pieces = [];
        $index = 0;

        foreach ($items as $item) {
            if ($job->thickness_mm > 0 && $item->thickness_mm > 0 && abs($item->thickness_mm - $job->thickness_mm) > 0.001) {
                throw CuttingException::because('thickness_mismatch', ['item' => (string) ($item->label ?? $item->id)]);
            }

            $polygon = null;
            $length = $item->length_mm;
            $width = $item->width_mm;

            if ($job->optimization_type === OptimizationType::TRUE_SHAPE_2D && is_array($item->contour_json) && count($item->contour_json) >= 3) {
                $polygon = PolygonGeometry::normalize(array_map(static fn (array $pt): array => [(float) $pt[0], (float) $pt[1]], $item->contour_json));
                [, , $length, $width] = PolygonGeometry::bbox($polygon);
            }

            for ($k = 0; $k < $item->quantity; $k++) {
                $pieces[] = new Piece(
                    $item->id, $index++, $length, $width, $item->left_angle_deg, $item->right_angle_deg, $item->grain_direction->value, $polygon,
                    $item->source_reference, $item->assembly_position,
                );
            }
        }

        return $pieces;
    }

    /**
     * @return list<StockUnit>
     */
    public function stocks(OptimizationJob $job): array
    {
        $kind = $job->optimization_type->stockKind()->value;
        $stocks = [];

        $profiles = StockProfile::query()->where('kind', $kind)->where('is_active', true)->get()
            ->filter(fn (StockProfile $p): bool => $this->sameGroup($job, $p->material, $p->alloy, $p->finish, $p->color, $p->thickness_mm));

        foreach ($profiles as $profile) {
            $stocks[] = new StockUnit('P:'.$profile->id, StockUnit::PROFILE, $profile->id, $profile->length_mm, $profile->width_mm, $profile->thickness_mm, $profile->unit_cost, $profile->available_quantity);
        }

        if ($job->remnant_priority_enabled) {
            $lots = RemnantLot::query()->where('kind', $kind)
                ->where(static fn ($q) => $q->where('status', RemnantStatus::AVAILABLE->value)->orWhere(static fn ($r) => $r->where('status', RemnantStatus::RESERVED->value)->where('reserved_job_id', $job->id)))
                ->get()
                ->filter(fn (RemnantLot $l): bool => $this->sameGroup($job, $l->material, $l->alloy, $l->finish, $l->color, $l->thickness_mm));

            foreach ($lots as $lot) {
                $stocks[] = new StockUnit(
                    'R:'.$lot->id, StockUnit::REMNANT, $lot->id, $lot->length_mm, $lot->width_mm, $lot->thickness_mm, $lot->unit_cost, 1,
                    $this->defects($lot->defect_zones), $lot->barcode,
                );
            }
        }

        return $stocks;
    }

    private function sameGroup(OptimizationJob $job, string $material, ?string $alloy, ?string $finish, ?string $color, float $thickness): bool
    {
        $eq = static fn (?string $wanted, ?string $actual): bool => $wanted === null || $wanted === '' || mb_strtolower($wanted) === mb_strtolower((string) $actual);

        return mb_strtolower($job->material) === mb_strtolower($material)
            && $eq($job->alloy, $alloy) && $eq($job->finish, $finish) && $eq($job->color, $color)
            && ($job->thickness_mm <= 0 || abs($job->thickness_mm - $thickness) <= 0.001);
    }

    /**
     * @param  list<array<string, mixed>>|null  $zones
     * @return list<array{x: float, y: float, width: float, height: float, type?: string}>
     */
    public function defects(?array $zones): array
    {
        $out = [];

        foreach ($zones ?? [] as $zone) {
            $out[] = ['x' => (float) ($zone['x'] ?? 0), 'y' => (float) ($zone['y'] ?? 0), 'width' => (float) ($zone['width'] ?? 0), 'height' => (float) ($zone['height'] ?? 0), 'type' => (string) ($zone['type'] ?? 'defect')];
        }

        return $out;
    }
}
