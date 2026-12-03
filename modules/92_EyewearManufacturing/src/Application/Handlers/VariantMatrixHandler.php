<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Application\Commands\GenerateEyewearVariantMatrixCommand;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\Gs1Codes;
use Modules\EyewearManufacturing\Domain\Services\LaserMarkingFormatter;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * Generates the four dimensional variant matrix of a model (Colorway x Caliber x Lens): one SKU per combination with its EAN-13, the
 * GTIN-14 / GS1-128 UDI payload, the hang tag barcode and the exact strings engraved on the left and right temple. Idempotent: a combination
 * that already exists is left untouched, so the matrix can be extended when a colorway or a caliber is added.
 */
final class VariantMatrixHandler
{
    public function __construct(private readonly Gs1Codes $gs1, private readonly LaserMarkingFormatter $laser) {}

    /**
     * @return array{created: int, existing: int, variants: Collection<int, Variant>}
     *
     * @throws EyewearException model_not_found, no_colorways, no_calibers, lens_not_allowed
     */
    public function generate(GenerateEyewearVariantMatrixCommand $command): array
    {
        $model = CollectionModel::query()->find($command->modelId) ?? throw EyewearException::because('model_not_found', [], 404);
        $colorways = Colorway::query()->where('model_id', $model->id)->where('is_active', true)->when($command->colorwayIds !== null, static fn ($query) => $query->whereIn('id', (array) $command->colorwayIds))->orderBy('code')->get();
        $calibers = Caliber::query()->where('model_id', $model->id)->when($command->caliberIds !== null, static fn ($query) => $query->whereIn('id', (array) $command->caliberIds))->orderBy('lens_width')->orderBy('bridge')->get();
        $lenses = $this->lenses($model, $command->lensTypes);

        if ($colorways->isEmpty()) {
            throw EyewearException::because('no_colorways');
        }

        if ($calibers->isEmpty()) {
            throw EyewearException::because('no_calibers');
        }

        return DB::transaction(function () use ($model, $colorways, $calibers, $lenses, $command): array {
            $sequence = Variant::query()->withTrashed()->count();
            $created = 0;
            $existing = 0;
            $touched = [];

            foreach ($colorways as $colorway) {
                foreach ($calibers as $caliber) {
                    foreach ($lenses as $lens) {
                        $found = Variant::query()->where('model_id', $model->id)->where('colorway_id', $colorway->id)->where('caliber_id', $caliber->id)->where('lens_type', $lens->value)->first();

                        if ($found !== null) {
                            $existing++;
                            $touched[] = $found;

                            continue;
                        }

                        $sequence = $this->nextFreeSequence($sequence);
                        $touched[] = $this->create($model, $colorway, $caliber, $lens, $sequence, $command->unitPrice);
                        $created++;
                    }
                }
            }

            return ['created' => $created, 'existing' => $existing, 'variants' => (new Collection($touched))->load(['colorway', 'caliber'])];
        });
    }

    /**
     * The exact strings of the temples for one combination, without saving anything (the preview of the configurator).
     *
     * @return array{left: string, right: string, caliber: string, sku: string}
     *
     * @throws EyewearException model_not_found, colorway_not_found, caliber_not_found
     */
    public function laserPreview(string $modelId, string $colorwayId, string $caliberId, ?string $lensType): array
    {
        $model = CollectionModel::query()->find($modelId) ?? throw EyewearException::because('model_not_found', [], 404);
        $colorway = Colorway::query()->where('model_id', $modelId)->find($colorwayId) ?? throw EyewearException::because('colorway_not_found', [], 404);
        $caliber = Caliber::query()->where('model_id', $modelId)->find($caliberId) ?? throw EyewearException::because('caliber_not_found', [], 404);
        $lens = $lensType !== null ? LensType::from($lensType) : null;
        $strings = $this->strings($model, $colorway, $caliber, $lens);

        return ['left' => $strings['left'], 'right' => $strings['right'], 'caliber' => $caliber->label, 'sku' => $this->sku($model, $colorway, $caliber, $lens ?? LensType::DEMO_LENS)];
    }

    /**
     * @param  list<string>|null  $requested
     * @return list<LensType>
     */
    private function lenses(CollectionModel $model, ?array $requested): array
    {
        $isPpe = $model->regulatory_class === RegulatoryClass::PPE_SUNGLASSES_ISO12312;
        $lenses = $requested === null
            ? ($isPpe ? [LensType::SUN_CAT_3] : [LensType::DEMO_LENS])
            : array_map(static fn (string $value): LensType => LensType::from($value), $requested);

        foreach ($lenses as $lens) {
            if ($lens->isSun() !== $isPpe) {
                throw EyewearException::because('lens_not_allowed', ['lens' => $lens->value, 'class' => $model->regulatory_class->value]);
            }
        }

        return $lenses;
    }

    private function create(CollectionModel $model, Colorway $colorway, Caliber $caliber, LensType $lens, int $sequence, float $unitPrice): Variant
    {
        $ean = $this->gs1->ean13((string) config('eyewear.gs1_company_prefix'), $sequence);
        $gtin = $this->gs1->gtin14($ean);
        $strings = $this->strings($model, $colorway, $caliber, $lens);
        $variant = new Variant([
            'model_id' => $model->id,
            'colorway_id' => $colorway->id,
            'caliber_id' => $caliber->id,
            'lens_type' => $lens->value,
            'sku' => $this->sku($model, $colorway, $caliber, $lens),
            'ean13' => $ean,
            'udi_di' => $gtin,
            'udi_payload' => $this->gs1->udiLabel($gtin)['human_readable'],
            'hangtag_barcode' => $this->gs1->hangTag((string) config('eyewear.hangtag_prefix'), $sequence),
            'laser_left' => $strings['left'],
            'laser_right' => $strings['right'],
            'front_image_url' => $colorway->front_image_url,
            'three_quarter_image_url' => $colorway->three_quarter_image_url,
            'unit_price' => $unitPrice,
            'stock_on_hand' => 0,
            'outlet_stock' => 0,
        ]);
        $variant->save();

        return $variant->refresh();
    }

    /**
     * @return array{left: string, right: string}
     */
    private function strings(CollectionModel $model, Colorway $colorway, Caliber $caliber, ?LensType $lens): array
    {
        $context = $this->laser->context($model->brand, $model->name, $colorway->name, $colorway->code, $caliber->label, $model->country_of_origin, $lens?->value, $lens?->filterCategory());

        return [
            'left' => $this->laser->render($model->laser_template_left ?: (string) config('eyewear.laser_template_left'), $context),
            'right' => $this->laser->render($model->laser_template_right ?: (string) config('eyewear.laser_template_right'), $context),
        ];
    }

    private function sku(CollectionModel $model, Colorway $colorway, Caliber $caliber, LensType $lens): string
    {
        return strtoupper($model->code.'-'.$colorway->code.'-'.str_replace('□', '-', $caliber->label).'-'.$lens->value);
    }

    /** The item reference of the next barcode: a sequence whose EAN-13 and hang tag are not taken yet. */
    private function nextFreeSequence(int $current): int
    {
        do {
            $current++;
            $ean = $this->gs1->ean13((string) config('eyewear.gs1_company_prefix'), $current);
        } while (Variant::query()->withTrashed()->where('ean13', $ean)->exists());

        return $current;
    }
}
