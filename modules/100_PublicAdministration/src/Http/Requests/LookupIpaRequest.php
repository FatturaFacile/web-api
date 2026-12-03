<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Rules\ValidPaCode;

final class LookupIpaRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        if (is_string($this->query('code'))) {
            $this->merge(['code' => PaCodeValidator::normalize($this->query('code'))]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'code' => ['required', 'string', new ValidPaCode('ipa')],
            'refresh' => ['nullable', 'boolean'],
        ];
    }
}
