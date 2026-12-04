<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;

/**
 * The pen capture of a signature written on a tablet in presence of an operator, with the consents of the signer.
 */
final class RecordGraphometricSignatureRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('signatures.send');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'strokes' => ['required', 'array', 'min:8', 'max:20000'],
            'strokes.*.x' => ['required', 'numeric', 'between:0,10000'],
            'strokes.*.y' => ['required', 'numeric', 'between:0,10000'],
            'strokes.*.pressure' => ['required', 'numeric', 'between:0,1'],
            'strokes.*.t' => ['required', 'numeric', 'between:0,600000'],
            'strokes.*.stroke' => ['nullable', 'integer', 'between:0,500'],
            'strokes.*.tilt_x' => ['nullable', 'numeric', 'between:-90,90'],
            'strokes.*.tilt_y' => ['nullable', 'numeric', 'between:-90,90'],
            'canvas' => ['required', 'array'],
            'canvas.width' => ['required', 'integer', 'between:100,4000'],
            'canvas.height' => ['required', 'integer', 'between:40,2000'],
            'device' => ['nullable', 'array'],
            'device.name' => ['nullable', 'string', 'max:120'],
            'device.pressure_supported' => ['nullable', 'boolean'],
            'image' => ['nullable', 'string', 'max:700000', 'regex:#^data:image/png;base64,[A-Za-z0-9+/=]+$#'],
            'consent_terms' => ['required', 'accepted'],
            'consent_legal' => ['required', 'accepted'],
            'identity' => ['nullable', 'array'],
            'identity.id_document_type' => ['nullable', 'string', 'max:40'],
            'identity.id_document_number' => ['nullable', 'string', 'max:60'],
            'identity.fiscal_code' => ['nullable', 'string', 'max:32'],
        ];
    }
}
