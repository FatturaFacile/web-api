<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * One-click acceptance of a purchase order, with the order confirmation number of the supplier if it has one.
 */
final class AcceptOrderRequest extends FormRequest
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
        return ['confirmation_number' => ['nullable', 'string', 'max:100']];
    }
}
