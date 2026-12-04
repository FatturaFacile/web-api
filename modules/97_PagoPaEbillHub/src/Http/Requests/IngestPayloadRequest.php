<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * A telematic receipt (RT) or a reporting flow (FDR) as text (XML or JSON): sent in the body or uploaded as a file.
 */
final class IngestPayloadRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'config_id' => ['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')],
            'format' => ['sometimes', Rule::in(['xml', 'json'])],
            'payload' => ['required_without:file', 'nullable', 'string', 'max:2000000'],
            'file' => ['required_without:payload', 'nullable', 'file', 'max:5120', 'mimes:xml,json,txt'],
        ];
    }

    public function payloadText(): string
    {
        $file = $this->file('file');

        return $file !== null ? (string) file_get_contents($file->getRealPath()) : (string) $this->input('payload');
    }

    public function payloadFormat(): string
    {
        $declared = (string) $this->input('format', '');

        if (in_array($declared, ['xml', 'json'], true)) {
            return $declared;
        }

        return str_starts_with(ltrim($this->payloadText()), '<') ? 'xml' : 'json';
    }
}
