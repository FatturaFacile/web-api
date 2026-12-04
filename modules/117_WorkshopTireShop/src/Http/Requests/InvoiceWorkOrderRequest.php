<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Convert a work order to an invoice (or preview the invoice).
 */
final class InvoiceWorkOrderRequest extends FormRequest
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
        return ['invoice_date' => ['nullable', 'date']];
    }
}
