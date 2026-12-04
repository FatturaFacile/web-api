<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Vlm;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Vlm\Support\VlmSignature;

/**
 * Callback of a lift gateway. Anyone can reach the route, so the request is authorized only when its signature (HMAC-SHA256 of the
 * raw body with the callback secret of the device) is valid.
 */
final class VlmCallbackRequest extends FormRequest
{
    public function authorize(): bool
    {
        $device = $this->device();

        return $device !== null
            && $device->is_active
            && VlmSignature::verify($this->getContent(), $this->header(VlmSignature::Header), $device->callback_secret);
    }

    /**
     * The lift the callback is for, whatever the company (the route has no session): its secret proves the caller.
     */
    public function device(): ?WmsVlmDevice
    {
        return WmsVlmDevice::withoutGlobalScopes()->whereKey((string) $this->route('deviceId'))->first();
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'correlation_id' => ['required', 'string', 'max:36'],
            'status' => ['required', Rule::in(['in_progress', 'completed', 'failed', 'cancelled'])],
            'quantity' => ['nullable', 'numeric', 'min:0'],
            'error' => ['nullable', 'string', 'max:1000'],
        ];
    }

    protected function failedAuthorization(): never
    {
        throw new HttpResponseException(response()->json(['success' => false, 'message' => 'Invalid callback signature.'], 401));
    }

    protected function failedValidation(Validator $validator): never
    {
        throw new HttpResponseException(response()->json(['success' => false, 'message' => 'Invalid callback payload.', 'errors' => $validator->errors()], 422));
    }
}
