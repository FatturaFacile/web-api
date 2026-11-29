<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Application\Commands\ExplodeEyewearParametricBomAndLaunchLotCommand;
use Modules\EyewearManufacturing\Application\Commands\TransferSubcontractStageCommand;
use Modules\EyewearManufacturing\Application\Services\NumberSequence;
use Modules\EyewearManufacturing\Domain\Enums\LotStatus;
use Modules\EyewearManufacturing\Domain\Enums\ProductionStage;
use Modules\EyewearManufacturing\Domain\Enums\StageStatus;
use Modules\EyewearManufacturing\Domain\Enums\TransferType;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\BomExplosionCalculator;
use Modules\EyewearManufacturing\Domain\Services\ScrapCalculator;
use Modules\EyewearManufacturing\Events\ProductionLotLaunched;
use Modules\EyewearManufacturing\Events\StageCompleted;
use Modules\EyewearManufacturing\Models\BomRule;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use Modules\EyewearManufacturing\Models\LotStage;
use Modules\EyewearManufacturing\Models\ProductionLot;
use Modules\EyewearManufacturing\Models\StageTransfer;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * Production lots: explodes the parametric bill of materials for a quantity of frames (the sheet material divided by the nesting yield,
 * the pieces to start enlarged by the physiological scrap of every stage), checks the raw material stock and launches the lot through the
 * chained subcontracting stages; then moves the semi-finished frames from workshop to workshop, issuing the triangulation delivery note
 * when they go directly from one workshop to the next, and books the finished frames into stock.
 *
 * @phpstan-import-type Rule from BomExplosionCalculator
 */
final class LotHandler
{
    public function __construct(
        private readonly BomExplosionCalculator $bom,
        private readonly ScrapCalculator $scrap,
        private readonly NumberSequence $numbers,
    ) {}

    /**
     * @return array{lot: ProductionLot|null, quantity_start: int, requirements: list<array<string, mixed>>, shortfalls: list<array<string, mixed>>, eta: string, stages: list<array<string, mixed>>}
     *
     * @throws EyewearException model_not_found, colorway_not_found, caliber_not_found, bom_empty, invalid_stage, material_shortfall
     */
    public function explodeAndLaunch(ExplodeEyewearParametricBomAndLaunchLotCommand $command): array
    {
        $model = CollectionModel::query()->find($command->modelId) ?? throw EyewearException::because('model_not_found', [], 404);
        $colorway = Colorway::query()->where('model_id', $model->id)->find($command->colorwayId) ?? throw EyewearException::because('colorway_not_found', [], 404);
        $caliber = Caliber::query()->where('model_id', $model->id)->find($command->caliberId) ?? throw EyewearException::because('caliber_not_found', [], 404);
        $rules = $this->bom->applicable($this->rules((string) $model->id), (string) $colorway->id, (string) $caliber->id);

        if ($rules === []) {
            throw EyewearException::because('bom_empty');
        }

        $stages = $this->stages($command->stages);
        $quantityStart = $this->scrap->startQuantity($command->quantity, array_map(static fn (array $stage): float => $stage['stage']->expectedScrapPercent(), $stages));
        $requirements = $this->bom->requirements($rules, $quantityStart);
        $shortfalls = array_values(array_filter($requirements, static fn (array $row): bool => $row['shortfall'] > 0));
        $start = new DateTimeImmutable($command->plannedStart ?? now()->toDateString());
        $eta = $this->scrap->eta($start, array_map(static fn (array $stage): int => $stage['stage']->days(), $stages));
        $plan = $this->plan($stages, $start, $quantityStart);

        if (! $command->launch) {
            return ['lot' => null, 'quantity_start' => $quantityStart, 'requirements' => $requirements, 'shortfalls' => $shortfalls, 'eta' => $eta->format('Y-m-d'), 'stages' => $plan];
        }

        if ($shortfalls !== [] && ! $command->allowShortfall) {
            throw EyewearException::because('material_shortfall', ['count' => count($shortfalls)]);
        }

        $lot = DB::transaction(function () use ($command, $model, $colorway, $caliber, $quantityStart, $requirements, $shortfalls, $start, $eta, $plan): ProductionLot {
            $lot = new ProductionLot([
                'model_id' => $model->id,
                'colorway_id' => $colorway->id,
                'caliber_id' => $caliber->id,
                'lens_type' => $command->lensType,
                'reference' => $this->numbers->next(ProductionLot::class, 'reference', 'LOT'),
                'quantity_planned' => $command->quantity,
                'quantity_start' => $quantityStart,
                'status' => LotStatus::IN_PRODUCTION->value,
                'current_stage' => $plan[0]['stage'],
                'planned_start' => $start->format('Y-m-d'),
                'eta' => $eta->format('Y-m-d'),
                'requirements' => $requirements,
                'shortfalls' => $shortfalls,
                'created_by' => $command->userId,
            ]);
            $lot->save();

            foreach ($plan as $index => $row) {
                (new LotStage([
                    'lot_id' => $lot->id,
                    'sequence' => $index + 1,
                    'stage' => $row['stage'],
                    'subcontractor_contact_id' => $row['subcontractor_contact_id'],
                    'status' => $index === 0 ? StageStatus::IN_PROGRESS->value : StageStatus::PENDING->value,
                    'quantity_in' => $index === 0 ? $quantityStart : 0,
                    'expected_scrap_percent' => $row['expected_scrap_percent'],
                    'expected_end' => $row['expected_end'],
                    'started_at' => $index === 0 ? now() : null,
                ]))->save();
            }

            Variant::query()->where('model_id', $model->id)->where('colorway_id', $colorway->id)->where('caliber_id', $caliber->id)
                ->when($command->lensType !== null, static fn ($query) => $query->where('lens_type', $command->lensType))
                ->update(['next_lot_eta' => $eta->format('Y-m-d')]);

            return $lot->refresh();
        });

        event(new ProductionLotLaunched((string) $lot->id, (string) $lot->reference, $command->quantity));

        return ['lot' => $lot, 'quantity_start' => $quantityStart, 'requirements' => $requirements, 'shortfalls' => $shortfalls, 'eta' => $eta->format('Y-m-d'), 'stages' => $plan];
    }

    /**
     * @return array{transfer: StageTransfer, lot: ProductionLot, stage: LotStage, next_stage: LotStage|null, over_scrap: bool}
     *
     * @throws EyewearException lot_not_found, lot_closed, stage_not_found, stage_not_active, quantity_mismatch
     */
    public function transfer(TransferSubcontractStageCommand $command): array
    {
        $result = DB::transaction(function () use ($command): array {
            $lot = ProductionLot::query()->whereKey($command->lotId)->lockForUpdate()->first() ?? throw EyewearException::because('lot_not_found', [], 404);

            if ($lot->status !== LotStatus::IN_PRODUCTION) {
                throw EyewearException::because('lot_closed', ['status' => $lot->status->value]);
            }

            $stage = LotStage::query()->where('lot_id', $lot->id)->whereKey($command->stageId)->first() ?? throw EyewearException::because('stage_not_found', [], 404);

            if ($stage->status !== StageStatus::IN_PROGRESS) {
                throw EyewearException::because('stage_not_active', ['status' => $stage->status->value]);
            }

            $in = $stage->quantity_in;
            $out = $command->quantityOut;
            $scrapQuantity = $command->scrapQuantity ?? $in - $out;

            if ($out < 1 || $scrapQuantity < 0 || $out + $scrapQuantity !== $in) {
                throw EyewearException::because('quantity_mismatch', ['in' => $in, 'out' => $out, 'scrap' => $scrapQuantity]);
            }

            $percent = $this->scrap->scrapPercent($in, $scrapQuantity);
            $stage->fill(['status' => StageStatus::DONE->value, 'quantity_out' => $out, 'scrap_quantity' => $scrapQuantity, 'scrap_percent' => $percent, 'completed_at' => now()])->save();

            $next = LotStage::query()->where('lot_id', $lot->id)->where('sequence', $stage->sequence + 1)->first();

            if ($next !== null) {
                if ($command->nextSubcontractorId !== null) {
                    $next->subcontractor_contact_id = $command->nextSubcontractorId;
                }

                $next->fill(['status' => StageStatus::IN_PROGRESS->value, 'quantity_in' => $out, 'started_at' => now()])->save();
                $lot->current_stage = $next->stage->value;
            }

            $type = $this->transferType($stage->subcontractor_contact_id, $next?->subcontractor_contact_id, $next !== null, $command->direct);
            $transfer = new StageTransfer([
                'lot_id' => $lot->id,
                'from_stage_id' => $stage->id,
                'to_stage_id' => $next?->id,
                'from_contact_id' => $stage->subcontractor_contact_id,
                'to_contact_id' => $next?->subcontractor_contact_id,
                'quantity' => $out,
                'scrap_quantity' => $scrapQuantity,
                'ddt_type' => $type->value,
                'ddt_number' => $type === TransferType::NONE ? null : $this->numbers->next(StageTransfer::class, 'ddt_number', $type === TransferType::TRIANGULATION ? 'DDT-TR' : 'DDT-RT'),
                'issued_at' => $type === TransferType::NONE ? null : now(),
                'notes' => $command->notes,
                'created_by' => $command->userId,
            ]);
            $transfer->save();

            $lot->quantity_scrap += $scrapQuantity;

            if ($next === null) {
                $lot->fill(['status' => LotStatus::COMPLETED->value, 'quantity_good' => $out, 'current_stage' => null, 'eta' => null]);
                $this->bookFinishedFrames($lot, $out);
            }

            $lot->save();

            return [
                'transfer' => $transfer->refresh(),
                'lot' => $lot->refresh(),
                'stage' => $stage->refresh(),
                'next_stage' => $next?->refresh(),
                'over_scrap' => $this->scrap->isOverScrap($percent, (float) $stage->expected_scrap_percent, (float) config('eyewear.scrap_variance_alert_points')),
            ];
        });

        event(new StageCompleted((string) $result['lot']->id, (string) $result['stage']->id, $result['stage']->stage->value, $result['transfer']->quantity, $result['transfer']->scrap_quantity));

        return $result;
    }

    /**
     * A workshop to workshop move with the delivery note issued by the house (triangulation), a return to the house when the goods come
     * back (or the lot ends) and no document when the same workshop keeps working on the frames.
     */
    private function transferType(?string $from, ?string $to, bool $hasNext, bool $direct): TransferType
    {
        if ($from === null) {
            return TransferType::NONE;
        }

        if (! $hasNext) {
            return TransferType::RETURN_TO_HOUSE;
        }

        if ($to === $from) {
            return TransferType::NONE;
        }

        return $to !== null && $direct ? TransferType::TRIANGULATION : TransferType::RETURN_TO_HOUSE;
    }

    private function bookFinishedFrames(ProductionLot $lot, int $good): void
    {
        $variants = Variant::query()->where('model_id', $lot->model_id)->where('colorway_id', $lot->colorway_id)->where('caliber_id', $lot->caliber_id);
        $target = (clone $variants)->when($lot->lens_type !== null, static fn ($query) => $query->where('lens_type', $lot->lens_type))->orderBy('lens_type')->first();
        $target?->increment('stock_on_hand', $good);
        $variants->update(['next_lot_eta' => null]);
    }

    /**
     * @return list<Rule>
     */
    private function rules(string $modelId): array
    {
        return BomRule::query()->where('model_id', $modelId)->get()->map(static fn (BomRule $rule): array => [
            'id' => (string) $rule->id,
            'colorway_id' => $rule->colorway_id,
            'caliber_id' => $rule->caliber_id,
            'component_type' => $rule->component_type->value,
            'component_code' => $rule->component_code,
            'description' => $rule->description,
            'thickness_mm' => $rule->thickness_mm,
            'quantity_per_unit' => $rule->quantity_per_unit,
            'yield_factor' => $rule->yield_factor,
            'unit' => $rule->unit,
            'galvanic_finish' => $rule->galvanic_finish,
            'stock_on_hand' => $rule->stock_on_hand,
        ])->all();
    }

    /**
     * @param  list<array<string, mixed>>  $requested  stage and subcontractor_contact_id of every stage; empty means the whole chain
     * @return list<array{stage: ProductionStage, subcontractor_contact_id: string|null}>
     */
    private function stages(array $requested): array
    {
        if ($requested === []) {
            return array_map(static fn (ProductionStage $stage): array => ['stage' => $stage, 'subcontractor_contact_id' => null], ProductionStage::cases());
        }

        $stages = [];

        foreach ($requested as $row) {
            $stage = ProductionStage::tryFrom((string) ($row['stage'] ?? ''));

            if ($stage === null || isset($stages[$stage->value])) {
                throw EyewearException::because('invalid_stage', ['stage' => (string) ($row['stage'] ?? '')]);
            }

            $contact = $row['subcontractor_contact_id'] ?? null;
            $stages[$stage->value] = ['stage' => $stage, 'subcontractor_contact_id' => $contact === null || $contact === '' ? null : (string) $contact];
        }

        $stages = array_values($stages);
        usort($stages, static fn (array $a, array $b): int => $a['stage']->order() <=> $b['stage']->order());

        return $stages;
    }

    /**
     * @param  list<array{stage: ProductionStage, subcontractor_contact_id: string|null}>  $stages
     * @return list<array{stage: string, subcontractor_contact_id: string|null, expected_scrap_percent: float, expected_end: string, quantity_in: int}>
     */
    private function plan(array $stages, DateTimeImmutable $start, int $quantityStart): array
    {
        $plan = [];
        $cursor = $start;

        foreach ($stages as $index => $row) {
            $cursor = $cursor->modify('+'.$row['stage']->days().' days');
            $plan[] = [
                'stage' => $row['stage']->value,
                'subcontractor_contact_id' => $row['subcontractor_contact_id'],
                'expected_scrap_percent' => $row['stage']->expectedScrapPercent(),
                'expected_end' => $cursor->format('Y-m-d'),
                'quantity_in' => $index === 0 ? $quantityStart : 0,
            ];
        }

        return $plan;
    }
}
