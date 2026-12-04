<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class DecideOnboardingRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()?->can('supplier-master.decide') === true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'decision' => ['required', Rule::in(['approve', 'reject'])],
            'notes' => [Rule::requiredIf($this->input('decision') === 'reject'), 'nullable', 'string', 'max:2000'],
        ];
    }
}
