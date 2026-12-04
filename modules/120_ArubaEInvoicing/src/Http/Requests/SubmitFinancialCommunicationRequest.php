<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Http\UploadedFile;
use Illuminate\Validation\Rule;
use InvalidArgumentException;
use Modules\ArubaEInvoicing\Application\Services\ArubaFinancialCommunicationService;

final class SubmitFinancialCommunicationRequest extends FormRequest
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
            'comunication_type' => ['required', Rule::in(ArubaFinancialCommunicationService::Types)],
            'file' => ['required', 'file', 'max:'.((int) (config('aruba_einvoicing.max_file_bytes') / 1024))],
            'aruba_user_id' => ['nullable', 'string', 'max:190'],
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
