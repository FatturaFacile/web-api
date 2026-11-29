<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Application\Commands\GenerateEyewearComplianceDocumentsCommand;
use Modules\EyewearManufacturing\Application\Services\NumberSequence;
use Modules\EyewearManufacturing\Domain\Enums\ComplianceFramework;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\Gs1Codes;
use Modules\EyewearManufacturing\Events\ComplianceDocumentsGenerated;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\ComplianceRecord;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * Regulatory documents of a model: the declaration of conformity (EU MDR 2017/745 for the Class I prescription frames, EU PPE 2016/425 for
 * the sunglasses), the GS1-128 UDI label payload of every variant and, for the sunglasses, the multilingual leaflet of the filter categories
 * 0 to 4. The data is frozen in the record, the printable documents are rendered from it in the language of the reader.
 */
final class ComplianceHandler
{
    public function __construct(private readonly Gs1Codes $gs1, private readonly NumberSequence $numbers) {}

    /**
     * @throws EyewearException model_not_found, no_variants, basic_udi_di_required, filter_category_required, locale_not_supported
     */
    public function generate(GenerateEyewearComplianceDocumentsCommand $command): ComplianceRecord
    {
        $model = CollectionModel::query()->find($command->modelId) ?? throw EyewearException::because('model_not_found', [], 404);
        $framework = $model->regulatory_class->framework();
        $variants = Variant::query()->with(['colorway', 'caliber'])->where('model_id', $model->id)->where('is_active', true)->orderBy('sku')->get();

        if ($variants->isEmpty()) {
            throw EyewearException::because('no_variants');
        }

        if ($framework === ComplianceFramework::MDR_2017_745 && ($model->basic_udi_di === null || $model->basic_udi_di === '')) {
            throw EyewearException::because('basic_udi_di_required');
        }

        $categories = $variants->map(static fn (Variant $variant): ?int => $variant->lens_type->filterCategory())->filter(static fn (?int $category): bool => $category !== null)->unique()->sort()->values()->all();

        if ($framework === ComplianceFramework::PPE_2016_425 && $categories === []) {
            throw EyewearException::because('filter_category_required');
        }

        $locales = $command->locales ?? (array) config('eyewear.leaflet_locales');

        foreach ($locales as $locale) {
            if (! in_array($locale, (array) config('eyewear.leaflet_locales'), true)) {
                throw EyewearException::because('locale_not_supported', ['locale' => $locale]);
            }
        }

        $issuedOn = $command->issuedOn ?? now()->toDateString();

        $record = DB::transaction(function () use ($model, $framework, $variants, $categories, $locales, $issuedOn, $command): ComplianceRecord {
            $record = new ComplianceRecord([
                'model_id' => $model->id,
                'framework' => $framework->value,
                'standard' => $model->iso_standard ?: $model->regulatory_class->standard(),
                'filter_category' => $categories === [] ? null : max($categories),
                'declaration_number' => $this->numbers->next(ComplianceRecord::class, 'declaration_number', $framework === ComplianceFramework::MDR_2017_745 ? 'DOC-MDR' : 'DOC-PPE'),
                'issued_on' => $issuedOn,
                'declaration' => $this->declaration($model, $framework, $variants->count(), $categories),
                'udi_labels' => $variants->map(fn (Variant $variant): array => $this->label($variant))->all(),
                'leaflet' => $framework === ComplianceFramework::PPE_2016_425 ? $this->leaflet($categories, $locales) : null,
                'generated_by' => $command->userId,
            ]);
            $record->save();

            return $record->refresh();
        });

        event(new ComplianceDocumentsGenerated((string) $record->id, (string) $record->declaration_number, $framework->value));

        return $record;
    }

    /**
     * @param  list<int>  $categories
     * @return array<string, mixed>
     */
    private function declaration(CollectionModel $model, ComplianceFramework $framework, int $variants, array $categories): array
    {
        $tenant = Tenant::query()->find($model->tenant_id);
        $mdr = $framework === ComplianceFramework::MDR_2017_745;

        return [
            'regulation' => $mdr ? '(EU) 2017/745' : '(EU) 2016/425',
            'route' => $mdr ? 'MDR_CLASS_I_ANNEX_IV' : 'PPE_CATEGORY_I_MODULE_A',
            'device_class' => $mdr ? 'I' : 'PPE_I',
            'manufacturer' => [
                'name' => (string) ($tenant?->legal_name ?: $tenant?->name),
                'vat_number' => $tenant?->vat_number,
                'country' => $tenant?->country,
            ],
            'model' => ['code' => $model->code, 'name' => $model->name, 'brand' => $model->brand, 'material' => $model->material->value, 'country_of_origin' => $model->country_of_origin],
            'basic_udi_di' => $model->basic_udi_di,
            'eudamed_reference' => $model->eudamed_reference,
            'standard' => $model->iso_standard ?: $model->regulatory_class->standard(),
            'filter_categories' => $categories,
            'variants' => $variants,
        ];
    }

    /**
     * @return array<string, string|null>
     */
    private function label(Variant $variant): array
    {
        $gtin = (string) ($variant->udi_di ?: $this->gs1->gtin14((string) $variant->ean13));
        $label = $this->gs1->udiLabel($gtin);

        return [
            'sku' => $variant->sku,
            'ean13' => $variant->ean13,
            'gtin14' => $gtin,
            'human_readable' => $label['human_readable'],
            'data' => $label['data'],
            'hangtag' => $variant->hangtag_barcode,
            'caliber' => $variant->caliber?->label,
            'colorway' => $variant->colorway?->code,
            'lens' => $variant->lens_type->value,
            'laser_left' => $variant->laser_left,
        ];
    }

    /**
     * The filter category leaflet in every requested language: light transmission range and the use / driving advice of each category.
     *
     * @param  list<int>  $categories
     * @param  list<string>  $locales
     * @return array<string, array<string, mixed>>
     */
    private function leaflet(array $categories, array $locales): array
    {
        $leaflet = [];

        foreach ($locales as $locale) {
            $rows = [];

            foreach ($categories as $category) {
                $range = (array) config('eyewear.filter_categories.'.$category);
                $rows[] = [
                    'category' => $category,
                    'transmission' => number_format((float) $range['min'], 0).' – '.number_format((float) $range['max'], 0).' %',
                    'name' => (string) __('eyewear.leaflet.category.'.$category.'.name', [], $locale),
                    'usage' => (string) __('eyewear.leaflet.category.'.$category.'.usage', [], $locale),
                ];
            }

            $leaflet[$locale] = [
                'title' => (string) __('eyewear.leaflet.title', [], $locale),
                'intro' => (string) __('eyewear.leaflet.intro', [], $locale),
                'categories' => $rows,
                'warnings' => array_map(static fn (string $key): string => (string) __('eyewear.leaflet.warnings.'.$key, [], $locale), ['driving', 'sun', 'care', 'children']),
            ];
        }

        return $leaflet;
    }
}
