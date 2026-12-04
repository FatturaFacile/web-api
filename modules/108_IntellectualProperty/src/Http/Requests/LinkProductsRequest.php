<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Link the catalog items (SKUs) a family protects.
 */
final class LinkProductsRequest extends FormRequest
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
            'product_skus' => ['present', 'array', 'max:500'],
            'product_skus.*' => ['string', 'max:100'],
        ];
    }
}
