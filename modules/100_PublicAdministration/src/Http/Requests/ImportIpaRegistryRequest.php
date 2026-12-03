<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ImportIpaRegistryRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:51200', 'extensions:txt,csv,tsv'],
        ];
    }
}
