<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;

/**
 * A signed file received from a customer or a supplier, to check cryptographically (PAdES, CAdES, XAdES).
 */
final class ValidateSignatureFileRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('signatures.view');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:15360', 'extensions:pdf,p7m,p7s,p7,xml'],
        ];
    }
}
