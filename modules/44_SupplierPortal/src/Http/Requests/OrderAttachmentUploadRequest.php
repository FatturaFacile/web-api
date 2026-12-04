<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\OrderAttachmentKind;

/**
 * A technical file uploaded on a purchase order and shared with the supplier (drawing, specification, certificate).
 */
final class OrderAttachmentUploadRequest extends FormRequest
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
        return [
            'file' => ['required', 'file', 'max:20480', 'extensions:pdf,png,jpg,jpeg,dxf,dwg,step,stp,iges,igs,zip,txt'],
            'kind' => ['required', Rule::in(OrderAttachmentKind::values())],
            'title' => ['nullable', 'string', 'max:255'],
            'purchase_order_line_id' => ['nullable', 'uuid'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'file.max' => (string) __('supplier_orders.validation.file_not_allowed'),
            'file.extensions' => (string) __('supplier_orders.validation.file_not_allowed'),
        ];
    }
}
