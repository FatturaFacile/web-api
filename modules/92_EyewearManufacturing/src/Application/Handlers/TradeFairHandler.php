<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Application\Commands\SubmitB2BEyewearTradeFairOrderCommand;
use Modules\EyewearManufacturing\Application\Queries\GetEyewearMatrixCatalogQuery;
use Modules\EyewearManufacturing\Application\Services\NumberSequence;
use Modules\EyewearManufacturing\Domain\Enums\OrderStatus;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\PopDisplayEvaluator;
use Modules\EyewearManufacturing\Events\TradeOrderSubmitted;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\PopDisplayRule;
use Modules\EyewearManufacturing\Models\TradeOrder;
use Modules\EyewearManufacturing\Models\TradeOrderLine;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * The showroom and trade fair side: the matrix catalogue with the ready stock against the next lot of every variant, the hang tag barcode
 * lookup, the live POP display eligibility of an order and the submission of the B2B order. A line is split into the frames that ship from
 * stock (reserved at once) and the frames that wait for the next production lot (with its ETA); the point of sale material earned by the
 * order is added as free of charge lines.
 *
 * @phpstan-import-type PopRule from PopDisplayEvaluator
 */
final class TradeFairHandler
{
    public function __construct(private readonly PopDisplayEvaluator $pop, private readonly NumberSequence $numbers) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function catalog(GetEyewearMatrixCatalogQuery $query): array
    {
        $models = CollectionModel::query()->with(['calibers', 'colorways'])->where('is_active', true)
            ->when($query->modelId !== null, static fn (Builder $builder) => $builder->whereKey($query->modelId))
            ->when($query->search !== null, static function (Builder $builder) use ($query): void {
                $like = '%'.strtolower((string) $query->search).'%';
                $builder->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$like])->orWhereRaw('LOWER(name) LIKE ?', [$like])->orWhereRaw('LOWER(brand) LIKE ?', [$like]));
            })
            ->orderBy('brand')->orderBy('name')->get();
        $variants = Variant::query()->whereIn('model_id', $models->pluck('id'))->where('is_active', true)
            ->when($query->lensType !== null, static fn (Builder $builder) => $builder->where('lens_type', $query->lensType))
            ->when($query->onlyAvailable, static fn (Builder $builder) => $builder->where(static fn (Builder $inner) => $inner->where('stock_on_hand', '>', 0)->orWhereNotNull('next_lot_eta')))
            ->orderBy('sku')->get()->groupBy('colorway_id');
        $labels = $models->flatMap(static fn (CollectionModel $model) => $model->calibers)->pluck('label', 'id');
        $catalog = [];

        foreach ($models as $model) {
            $catalog[] = [
                'model_id' => (string) $model->id,
                'code' => $model->code,
                'name' => $model->name,
                'brand' => $model->brand,
                'regulatory_class' => $model->regulatory_class->value,
                'calibers' => $model->calibers->sortBy('lens_width')->values()->map(static fn ($caliber): array => ['id' => (string) $caliber->id, 'label' => $caliber->label])->all(),
                'colorways' => $model->colorways->where('is_active', true)->sortBy('code')->values()->map(fn ($colorway): array => [
                    'id' => (string) $colorway->id,
                    'code' => $colorway->code,
                    'name' => $colorway->name,
                    'front_image_url' => $colorway->front_image_url,
                    'three_quarter_image_url' => $colorway->three_quarter_image_url,
                    'variants' => ($variants[$colorway->id] ?? collect())->map(fn (Variant $variant): array => $this->variantRow($variant, (string) ($labels[$variant->caliber_id] ?? '')))->values()->all(),
                ])->all(),
            ];
        }

        return $catalog;
    }

    /**
     * @throws EyewearException barcode_not_found
     */
    public function lookup(string $barcode): Variant
    {
        $code = trim($barcode);
        $variant = Variant::query()
            ->where(static fn (Builder $inner) => $inner->where('hangtag_barcode', $code)->orWhere('ean13', $code)->orWhere('sku', strtoupper($code)))
            ->first();

        return $variant ?? throw EyewearException::because('barcode_not_found', ['barcode' => $code], 404);
    }

    /**
     * Availability split, totals and POP eligibility of an order that is still being typed.
     *
     * @param  list<array<string, mixed>>  $lines
     * @return array{lines: list<array<string, mixed>>, total_quantity: int, total_amount: float, distinct_models: int, pop: list<array<string, mixed>>}
     */
    public function preview(array $lines): array
    {
        $resolved = $this->resolve($lines);

        return $this->evaluate($resolved);
    }

    /**
     * @throws EyewearException barcode_not_found, variant_not_found, order_empty
     */
    public function submit(SubmitB2BEyewearTradeFairOrderCommand $command): TradeOrder
    {
        $order = DB::transaction(function () use ($command): TradeOrder {
            $resolved = $this->resolve($command->lines, true);
            $evaluation = $this->evaluate($resolved);
            $order = new TradeOrder([
                'customer_contact_id' => $command->customerContactId,
                'reference' => $this->numbers->next(TradeOrder::class, 'reference', 'ORD'),
                'campaign' => $command->campaign,
                'status' => OrderStatus::SUBMITTED->value,
                'total_quantity' => $evaluation['total_quantity'],
                'total_amount' => $evaluation['total_amount'],
                'pop_assignments' => array_values(array_filter($evaluation['pop'], static fn (array $row): bool => $row['earned'])),
                'created_by' => $command->userId,
            ]);
            $order->save();

            foreach ($resolved as $row) {
                $variant = $row['variant'];
                $variant->decrement('stock_on_hand', $row['ready']);
                (new TradeOrderLine([
                    'order_id' => $order->id,
                    'variant_id' => $variant->id,
                    'description' => $variant->sku,
                    'quantity' => $row['quantity'],
                    'ready_quantity' => $row['ready'],
                    'production_quantity' => $row['production'],
                    'eta' => $row['production'] > 0 ? $variant->next_lot_eta : null,
                    'unit_price' => $variant->unit_price,
                ]))->save();
            }

            foreach ($evaluation['pop'] as $rule) {
                if ($rule['earned']) {
                    (new TradeOrderLine([
                        'order_id' => $order->id,
                        'pop_rule_id' => $rule['rule_id'],
                        'description' => $rule['code'],
                        'quantity' => $rule['free_units'],
                        'ready_quantity' => $rule['free_units'],
                        'unit_price' => 0,
                        'is_free' => true,
                    ]))->save();
                }
            }

            return $order->refresh();
        });

        event(new TradeOrderSubmitted((string) $order->id, (string) $order->reference, $order->total_quantity));

        return $order;
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return list<array{variant: Variant, quantity: int, ready: int, production: int}>
     */
    private function resolve(array $lines, bool $lock = false): array
    {
        $merged = [];

        foreach ($lines as $line) {
            $quantity = max(1, (int) ($line['quantity'] ?? 1));
            $variant = ! empty($line['variant_id'])
                ? (Variant::query()->when($lock, static fn (Builder $builder) => $builder->lockForUpdate())->find((string) $line['variant_id']) ?? throw EyewearException::because('variant_not_found', [], 404))
                : $this->lookup((string) ($line['barcode'] ?? ''));
            $key = (string) $variant->id;
            $merged[$key] = ['variant' => $variant, 'quantity' => ($merged[$key]['quantity'] ?? 0) + $quantity];
        }

        if ($merged === []) {
            throw EyewearException::because('order_empty');
        }

        return array_values(array_map(static function (array $row): array {
            $ready = min($row['quantity'], max(0, $row['variant']->stock_on_hand));

            return $row + ['ready' => $ready, 'production' => $row['quantity'] - $ready];
        }, $merged));
    }

    /**
     * @param  list<array{variant: Variant, quantity: int, ready: int, production: int}>  $resolved
     * @return array{lines: list<array<string, mixed>>, total_quantity: int, total_amount: float, distinct_models: int, pop: list<array<string, mixed>>}
     */
    private function evaluate(array $resolved): array
    {
        $quantity = array_sum(array_column($resolved, 'quantity'));
        $cents = 0;
        $models = [];
        $lines = [];

        foreach ($resolved as $row) {
            $variant = $row['variant'];
            $cents += (int) round((float) $variant->unit_price * 100) * $row['quantity'];
            $models[(string) $variant->model_id] = true;
            $lines[] = $this->variantRow($variant, (string) $variant->caliber?->label) + [
                'quantity' => $row['quantity'],
                'ready_quantity' => $row['ready'],
                'production_quantity' => $row['production'],
                'eta' => $row['production'] > 0 ? $variant->next_lot_eta?->toDateString() : null,
            ];
        }

        $amount = round($cents / 100, 2);

        return [
            'lines' => $lines,
            'total_quantity' => $quantity,
            'total_amount' => $amount,
            'distinct_models' => count($models),
            'pop' => $this->pop->evaluate($this->rules(), $quantity, $amount, count($models)),
        ];
    }

    /**
     * The active rules of the company; a rule of the company replaces the standard one with the same code.
     *
     * @return list<PopRule>
     */
    private function rules(): array
    {
        $byCode = [];

        foreach (PopDisplayRule::query()->where('is_active', true)->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')->get() as $rule) {
            $byCode[$rule->code] = [
                'id' => (string) $rule->id,
                'code' => $rule->code,
                'display_type' => $rule->display_type->value,
                'min_quantity' => $rule->min_quantity,
                'min_amount' => $rule->min_amount,
                'min_distinct_models' => $rule->min_distinct_models,
                'free_units' => $rule->free_units,
                'product_id' => $rule->product_id,
            ];
        }

        return array_values($byCode);
    }

    /**
     * @return array<string, mixed>
     */
    private function variantRow(Variant $variant, string $caliberLabel): array
    {
        $ready = $variant->stock_on_hand >= (int) config('eyewear.ready_to_ship_threshold');

        return [
            'id' => (string) $variant->id,
            'sku' => $variant->sku,
            'caliber_id' => (string) $variant->caliber_id,
            'caliber_label' => $caliberLabel,
            'lens_type' => $variant->lens_type->value,
            'ean13' => $variant->ean13,
            'hangtag_barcode' => $variant->hangtag_barcode,
            'unit_price' => $variant->unit_price,
            'ready_stock' => max(0, $variant->stock_on_hand),
            'next_lot_eta' => $variant->next_lot_eta?->toDateString(),
            'availability' => $ready ? 'READY_TO_SHIP' : ($variant->next_lot_eta !== null ? 'IN_PRODUCTION' : 'OUT_OF_STOCK'),
        ];
    }
}
