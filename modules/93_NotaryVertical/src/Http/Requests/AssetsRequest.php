<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NotaryVertical\Domain\Enums\AssetType;

/**
 * Replace the assets (real estate, company shares) of a dossier.
 */
final class AssetsRequest extends FormRequest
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
            'assets' => ['present', 'array', 'max:50'],
            'assets.*.asset_type' => ['required', Rule::enum(AssetType::class)],
            'assets.*.description' => ['nullable', 'string', 'max:200'],
            'assets.*.foglio' => ['nullable', 'string', 'max:20'],
            'assets.*.particella' => ['nullable', 'string', 'max:20'],
            'assets.*.subalterno' => ['nullable', 'string', 'max:20'],
            'assets.*.cadastral_category' => ['nullable', 'string', 'max:10'],
            'assets.*.cadastral_income' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'assets.*.is_appurtenance' => ['nullable', 'boolean'],
            'assets.*.egrid' => ['nullable', 'string', 'max:40'],
            'assets.*.grundbuch_folio' => ['nullable', 'string', 'max:40'],
            'assets.*.zefix_uid' => ['nullable', 'string', 'regex:/^CHE-\d{3}\.\d{3}\.\d{3}$/'],
            'assets.*.declared_price' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
        ];
    }
}
