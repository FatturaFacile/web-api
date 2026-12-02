<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Promotion of a virtual catalogue article to a product: optional markup on cost or an explicit sale price for a new product.
 */
final class PromoteItemRequest extends FormRequest
{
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
            'markup_percent' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'sale_price' => ['nullable', 'numeric', 'min:0'],
        ];
    }
}
