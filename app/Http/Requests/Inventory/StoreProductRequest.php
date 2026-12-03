<?php

declare(strict_types=1);

namespace App\Http\Requests\Inventory;

use App\Http\Requests\Concerns\CustomsOriginRules;
use Illuminate\Foundation\Http\FormRequest;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\Concerns\ValidatesCustomFields;

/**
 * Creation of a product. `min_stock` is the reorder threshold watched by the low stock dashboard widget; null means
 * the product is not monitored.
 */
class StoreProductRequest extends FormRequest
{
    use CustomsOriginRules;
    use ValidatesCustomFields;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            ...$this->customFieldRules(CustomFieldEntity::Product),
            ...$this->customsOriginRules(),
            'sku' => ['required', 'string', 'max:50'],
            'barcode' => ['nullable', 'string', 'max:50'],
            'name' => ['required', 'string'],
            'description' => ['nullable', 'string'],
            'unit_measure' => ['required', 'string', 'max:10'],
            'cost_price' => ['required', 'numeric', 'min:0'],
            'sale_price' => ['required', 'numeric', 'min:0'],
            'tax_rate' => ['required', 'numeric', 'min:0'],
            'hs_code' => ['nullable', 'string'],
            'min_stock' => ['nullable', 'numeric', 'min:0'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function attributes(): array
    {
        return $this->customFieldAttributes(CustomFieldEntity::Product);
    }
}
