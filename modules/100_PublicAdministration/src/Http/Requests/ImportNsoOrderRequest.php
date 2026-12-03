<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;

/**
 * A UBL document of the NSO imported by hand (testing and fallback of the PEPPOL channel): the XML text or the file, and optionally the cycle when the
 * profile of the document does not state it.
 */
final class ImportNsoOrderRequest extends FormRequest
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
            'xml' => ['required_without:file', 'nullable', 'string', 'max:5000000'],
            'file' => ['required_without:xml', 'nullable', 'file', 'max:5120', 'extensions:xml'],
            'cycle' => ['nullable', Rule::enum(NsoCycle::class)],
        ];
    }

    public function xml(): string
    {
        $file = $this->file('file');

        return $file !== null ? (string) file_get_contents($file->getRealPath()) : (string) $this->input('xml');
    }
}
