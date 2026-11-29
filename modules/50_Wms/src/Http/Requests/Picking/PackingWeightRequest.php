<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\WeightSource;

/**
 * The weight of a parcel and where it comes from.
 */
final class PackingWeightRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'source' => ['required', 'string', Rule::enum(WeightSource::class)],
            'weight_kg' => ['required_unless:source,theoretical', 'nullable', 'numeric', 'gt:0', 'max:99999'],
        ];
    }
}
