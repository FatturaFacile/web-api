<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The decision of the approver of the current approval step. The authority of the user over the step is checked by
 * LeaveApprovalChainService, not by a role.
 */
final class DecideApprovalStepRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'decision' => ['required', Rule::in(['approve', 'reject'])],
            'comment' => ['required_if:decision,reject', 'nullable', 'string', 'max:1000'],
        ];
    }
}
