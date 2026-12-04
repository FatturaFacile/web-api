<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The calendar year of the F24 deadlines (the current year when omitted); access is decided by module.access.
 */
final class F24DeadlinesRequest extends FormRequest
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
        return ['year' => ['nullable', 'integer', 'min:2000', 'max:2100']];
    }

    public function year(): int
    {
        return (int) ($this->validated('year') ?? now()->year);
    }
}
