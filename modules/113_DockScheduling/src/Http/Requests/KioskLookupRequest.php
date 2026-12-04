<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;

final class KioskLookupRequest extends FormRequest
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
            'qr_code' => ['nullable', 'string', 'max:80', 'required_without:reference'],
            'reference' => ['nullable', 'string', 'max:20', 'required_without:qr_code'],
            'plate' => ['nullable', 'string', 'max:20', 'required_with:reference'],
            'locale' => ['nullable', Rule::in(DriverLanguage::values())],
        ];
    }
}
