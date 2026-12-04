<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\OrderAttachmentKind;

/**
 * Shares with the supplier a file that is already attached to the purchase order.
 */
final class OrderAttachmentShareRequest extends FormRequest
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
            'attachment_id' => ['required', 'uuid'],
            'kind' => ['required', Rule::in(OrderAttachmentKind::values())],
            'title' => ['nullable', 'string', 'max:255'],
            'purchase_order_line_id' => ['nullable', 'uuid'],
        ];
    }
}
