<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Create or change a letterhead profile (commercial brand stationery).
 */
final class LetterheadProfileRequest extends FormRequest
{
    private const string IBAN = '/^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$/';

    private const string COLOR = '/^#[0-9A-Fa-f]{6}$/';

    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        $normalised = [];

        foreach (['iban_chf', 'iban_eur', 'qr_iban'] as $key) {
            if (is_string($this->input($key))) {
                $normalised[$key] = strtoupper((string) preg_replace('/\s+/', '', $this->input($key))) ?: null;
            }
        }

        $this->merge($normalised);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'brand_name' => ['required', 'string', 'max:120'],
            'logo_asset_path' => ['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./'],
            'secondary_logo_path' => ['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./'],
            'header_html_json' => ['nullable', 'array'],
            'footer_html_json' => ['nullable', 'array'],
            'primary_color_hex' => ['nullable', 'regex:'.self::COLOR],
            'accent_color_hex' => ['nullable', 'regex:'.self::COLOR],
            'iban_chf' => ['nullable', 'string', 'regex:'.self::IBAN],
            'iban_eur' => ['nullable', 'string', 'regex:'.self::IBAN],
            'qr_iban' => ['nullable', 'string', 'regex:'.self::IBAN],
            'is_default' => ['sometimes', 'boolean'],
        ];
    }
}
