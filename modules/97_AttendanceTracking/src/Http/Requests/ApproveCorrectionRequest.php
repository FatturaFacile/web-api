<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Approval of a correction request: the decision carries no body.
 */
final class ApproveCorrectionRequest extends FormRequest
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
        return [];
    }
}
