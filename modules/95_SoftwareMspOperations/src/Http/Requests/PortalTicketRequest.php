<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Support request opened by a customer in the portal, linked to its IT assets.
 */
final class PortalTicketRequest extends FormRequest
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
            'subject' => ['required', 'string', 'max:200'],
            'description' => ['required', 'string', 'max:5000'],
            'priority' => ['nullable', Rule::in(['low', 'medium', 'high', 'critical'])],
            'asset_ids' => ['nullable', 'array', 'max:20'],
            'asset_ids.*' => ['uuid'],
        ];
    }
}
