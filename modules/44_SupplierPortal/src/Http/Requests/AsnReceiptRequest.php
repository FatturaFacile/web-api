<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Links a posted goods receipt to a shipping notice, so that the notice follows what the warehouse received.
 */
final class AsnReceiptRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['purchase_receipt_id' => ['required', 'uuid']];
    }
}
