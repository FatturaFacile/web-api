<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Domain\Enums\ObligationType;

final class SaveClmObligationRequest extends FormRequest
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
        $isUpdate = $this->isMethod('PUT') || $this->isMethod('PATCH');

        return [
            'title' => [$isUpdate ? 'sometimes' : 'required', 'string', 'max:255'],
            'description' => ['nullable', 'string', 'max:3000'],
            'obligation_type' => [$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ObligationType::values())],
            'owner_user_id' => ['nullable', 'uuid'],
            'due_date' => [$isUpdate ? 'sometimes' : 'required', 'date'],
            'recurrence_rule' => ['nullable', 'string', 'max:255'],
            'status' => ['sometimes', 'string', Rule::in(ObligationStatus::values())],
        ];
    }
}
