<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\ChecklistStep;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\PhotoKind;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Complete a service visit with its readings, checklist, consumables, photos and register facts.
 */
final class CompleteVisitRequest extends FormRequest
{
    use PoolRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $photoLimit = (int) config('pool_wellness.visit.photo_max_kilobytes') * 1400;

        return array_merge([
            'completed_at' => ['nullable', 'date'],
            'checklist' => ['nullable', 'array', 'max:40'],
            'checklist.*.code' => ['required', Rule::enum(ChecklistStep::class)],
            'checklist.*.done' => ['required', 'boolean'],
            'checklist.*.note' => ['nullable', 'string', 'max:500'],
            'consumables' => ['nullable', 'array', 'max:60'],
            'consumables.*.product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'consumables.*.chemical_code' => ['nullable', Rule::enum(ChemicalCode::class)],
            'consumables.*.description' => ['required', 'string', 'max:200'],
            'consumables.*.quantity' => ['required', 'numeric', 'gt:0', 'max:10000000'],
            'consumables.*.unit' => ['required', Rule::in(['G', 'ML', 'KG', 'L', 'PCS'])],
            'consumables.*.unit_price' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'consumables.*.from_van_stock' => ['nullable', 'boolean'],
            'van_warehouse_id' => ['nullable', 'uuid', $this->inTenant('warehouses')],
            'photos' => ['nullable', 'array', 'max:8'],
            'photos.*.kind' => ['required', Rule::enum(PhotoKind::class)],
            'photos.*.data_url' => ['required', 'string', 'max:'.$photoLimit],
            'technician_notes' => ['nullable', 'string', 'max:4000'],
            'backwash_performed' => ['nullable', 'boolean'],
            'water_makeup_m3' => ['nullable', 'numeric', 'min:0', 'max:100000'],
        ], $this->readingRules('readings', true, true));
    }
}
