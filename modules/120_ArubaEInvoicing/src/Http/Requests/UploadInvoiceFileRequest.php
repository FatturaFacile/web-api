<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Http\UploadedFile;
use InvalidArgumentException;

/**
 * File of a FatturaPA invoice (XML, or P7M / XAdES when already signed) to check or send to Aruba. The 5 MB limit of Aruba is checked here too.
 */
final class UploadInvoiceFileRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:'.((int) (config('aruba_einvoicing.max_file_bytes') / 1024))],
            'dry_run' => ['sometimes', 'boolean'],
            'skip_extra_schema' => ['sometimes', 'boolean'],
            'sender_vat' => ['nullable', 'string', 'max:20'],
            'queue' => ['sometimes', 'boolean'],
        ];
    }

    public function content(): string
    {
        return (string) file_get_contents($this->uploaded()->getRealPath());
    }

    public function fileName(): string
    {
        return basename($this->uploaded()->getClientOriginalName());
    }

    private function uploaded(): UploadedFile
    {
        $file = $this->file('file');

        return $file instanceof UploadedFile ? $file : throw new InvalidArgumentException('The upload is missing.');
    }
}
