<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ArubaEInvoicing\Application\Services\ArubaDocumentService;

final class RequestDownloadRequest extends FormRequest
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
            'direction' => ['required', Rule::in(['out', 'in'])],
            'ids' => ['required', 'array', 'min:1', 'max:100'],
            'ids.*' => ['uuid'],
            'types' => ['required', 'array', 'min:1'],
            'types.*' => [Rule::in(ArubaDocumentService::DownloadTypes)],
        ];
    }
}
