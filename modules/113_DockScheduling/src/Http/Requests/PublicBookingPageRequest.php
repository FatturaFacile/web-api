<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;

final class PublicBookingPageRequest extends FormRequest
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
            'locale' => ['nullable', Rule::in(DriverLanguage::values())],
            'date' => ['nullable', 'date_format:Y-m-d'],
        ];
    }
}
