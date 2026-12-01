<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DangerousGoods\Domain\Enums\QuantityBasis;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;

/**
 * Create or change an entry of the company's own UN catalogue.
 */
final class SaveUnCatalogEntryRequest extends FormRequest
{
    public const array HAZARD_CLASSES = ['1', '2.1', '2.2', '2.3', '3', '4.1', '4.2', '4.3', '5.1', '5.2', '6.1', '6.2', '7', '8', '9'];

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'un_number' => [$required, 'string', 'regex:/^\d{4}$/'],
            'proper_shipping_name_it' => [$required, 'string', 'max:300'],
            'proper_shipping_name_de' => [$required, 'string', 'max:300'],
            'proper_shipping_name_fr' => [$required, 'string', 'max:300'],
            'proper_shipping_name_en' => [$required, 'string', 'max:300'],
            'hazard_class' => [$required, 'string', Rule::in(self::HAZARD_CLASSES)],
            'classification_code' => ['nullable', 'string', 'max:10'],
            'packing_group' => ['nullable', 'string', Rule::in(['I', 'II', 'III'])],
            'labels' => [$required, 'array'],
            'labels.*' => ['string', 'max:6'],
            'tunnel_restriction_code' => ['nullable', 'string', function (string $attribute, mixed $value, \Closure $fail): void {
                if (app(TunnelCodeResolver::class)->normalize((string) $value) === null) {
                    $fail($attribute);
                }
            }],
            'transport_category' => [$required, 'integer', 'between:0,4'],
            'quantity_basis' => [$required, Rule::enum(QuantityBasis::class)],
            'lq_max_quantity' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'lq_unit' => ['nullable', 'string', Rule::in(['ML', 'G', 'L', 'KG'])],
            'eq_code' => ['nullable', 'string', 'regex:/^E[0-5]$/'],
            'special_provisions' => ['nullable', 'array'],
            'special_provisions.*' => ['string', 'max:20'],
            'environmental_hazard' => ['sometimes', 'boolean'],
            'requires_technical_name' => ['sometimes', 'boolean'],
        ];
    }
}
