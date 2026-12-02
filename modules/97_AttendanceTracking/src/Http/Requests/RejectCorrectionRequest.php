<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Rejection of a correction request: the reason is mandatory.
 */
final class RejectCorrectionRequest extends FormRequest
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
        return ['rejection_reason' => ['required', 'string', 'min:3', 'max:1000']];
    }
}
