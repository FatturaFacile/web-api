<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Clones the active production tenant into a staging sandbox. MaskPiiOnClone defaults to true: unmasked clones are an explicit choice of the administrator.
 */
final class CloneSandboxRequest extends FormRequest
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
            'mask_pii_on_clone' => ['sometimes', 'boolean'],
            'ttl_hours' => ['nullable', 'integer', 'min:1', 'max:'.(int) config('sandbox_demo.max_ttl_hours', 336)],
            'locale' => ['nullable', 'string', Rule::in(['it', 'en', 'de', 'fr'])],
        ];
    }
}
