<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;

/**
 * Refresh the trusted lists the validator relies on, one source or all.
 */
final class SyncTrustListsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('signatures.configure');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'source' => ['nullable', 'string', Rule::in(SignatureTrustAnchor::Sources)],
        ];
    }
}
