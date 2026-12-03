<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A delegation of approvals to a substitute for a period. Without delegator_user_id the delegator is the user; HR and
 * administrators can set it for others (checked by the controller).
 */
final class SaveLeaveApprovalDelegationRequest extends FormRequest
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
            'delegator_user_id' => ['sometimes', 'uuid'],
            'delegate_user_id' => ['required', 'uuid'],
            'valid_from' => ['required', 'date_format:Y-m-d'],
            'valid_to' => ['required', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'reason' => ['nullable', 'string', 'max:255'],
        ];
    }
}
