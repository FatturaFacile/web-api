<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Create or change a release note.
 */
final class SaveReleaseNoteRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->required();

        return [
            'product_name' => [$required, 'string', 'max:160'],
            'version' => [$required, 'string', 'max:40'],
            'title' => [$required, 'string', 'max:200'],
            'summary' => ['nullable', 'string', 'max:2000'],
            'body' => [$required, 'string', 'max:100000'],
            'customer_ids' => ['nullable', 'array', 'max:500'],
            'customer_ids.*' => ['uuid', $this->inTenant('contacts')],
        ];
    }
}
