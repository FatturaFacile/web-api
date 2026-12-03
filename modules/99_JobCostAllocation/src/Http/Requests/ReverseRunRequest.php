<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Reverse a consolidated run; the reason goes on the run for the audit trail. */
final class ReverseRunRequest extends FormRequest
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
        return ['reason' => ['required', 'string', 'min:3', 'max:1000']];
    }
}
