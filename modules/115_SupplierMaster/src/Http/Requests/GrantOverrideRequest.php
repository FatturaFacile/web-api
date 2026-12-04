<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierMaster\Services\OverrideService;

final class GrantOverrideRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()?->can('supplier-master.override') === true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'actions' => ['required', 'array', 'min:1'],
            'actions.*' => [Rule::in(['create', 'approve', 'issue', 'payment'])],
            'reason' => ['required', 'string', 'min:'.OverrideService::MinReasonLength, 'max:2000'],
            'valid_until' => ['nullable', 'date', 'after_or_equal:today'],
        ];
    }
}
