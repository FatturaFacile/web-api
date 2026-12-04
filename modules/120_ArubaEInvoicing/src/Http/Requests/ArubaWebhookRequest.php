<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;
use Modules\ArubaEInvoicing\Application\Services\ArubaConfigurationService;
use Modules\ArubaEInvoicing\Application\Services\ArubaWebhookService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Payload of the callbacks of Aruba (chapter 14). The endpoint is authenticated by the API key before the body is read; a body that does not match
 * the specification is answered with 400, which is what Aruba expects.
 */
final class ArubaWebhookRequest extends FormRequest
{
    private ?ArubaConfiguration $configuration = null;

    /**
     * Authentication comes before the body is read: the API key of the tenant (Authorization header) and, when configured, the source IP.
     */
    public function authorize(): bool
    {
        $service = app(ArubaWebhookService::class);

        if (! $this->endpointIsKnown() || ! $service->ipAllowed($this)) {
            return false;
        }

        $this->configuration = $service->authenticate($this);

        return $this->configuration !== null;
    }

    public function configuration(): ArubaConfiguration
    {
        return $this->configuration ?? throw new HttpResponseException(response()->json(['success' => false, 'message' => __('aruba.errors.webhook_unauthorized')], 401));
    }

    protected function failedAuthorization(): void
    {
        throw new HttpResponseException(response()->json(['success' => false, 'message' => __('aruba.errors.webhook_unauthorized')], $this->endpointIsKnown() ? 401 : 404));
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $common = ['username' => ['required', 'string']];
        $account = [
            ...$common,
            'countryCode' => ['required', 'string', 'max:2'],
            'vatCode' => ['required', 'string', 'max:30'],
            'fiscalCode' => ['required', 'string', 'max:30'],
        ];

        return match ($this->route('endpoint')) {
            'createInvoice' => [
                ...$account,
                'sdiIdentification' => ['required', 'string'],
                'sdiInvoiceFileName' => ['required', 'string'],
                'invoiceXmlBase64' => ['required', 'string'],
                'sdiMetadataFileName' => ['required', 'string'],
                'metadataXmlBase64' => ['required', 'string'],
            ],
            'createNotification' => [
                ...$account,
                'inOut' => ['required', Rule::in(['IN', 'OUT', 'in', 'out'])],
                'notifyType' => ['required', 'string', 'max:20'],
                'sdiIdentification' => ['required', 'string'],
                'notifyFileName' => ['required', 'string'],
                'notifyXmlBase64' => ['required', 'string'],
                'notificationDate' => ['nullable', 'date'],
            ],
            'updateInvoiceStatus' => [
                ...$account,
                'invoiceFileName' => ['required', 'string'],
                'sdiIdentification' => ['present', 'nullable', 'string'],
                'status' => ['required', Rule::in(['Inviata', 'Errore Elaborazione'])],
                'errorDescription' => ['nullable', 'string', 'required_if:status,Errore Elaborazione'],
                'updateDate' => ['nullable', 'date'],
            ],
            'updateUsage' => [
                ...$common,
                'maxSpaceKB' => ['required', 'numeric'],
                'usedSpaceKB' => ['required', 'numeric'],
            ],
            default => [],
        };
    }

    /**
     * Aruba retries on anything that is not 200, 400 or 500, and 400 tells it the call itself is wrong.
     */
    protected function failedValidation(Validator $validator): void
    {
        throw new HttpResponseException(response()->json([
            'success' => false,
            'message' => __('aruba.errors.webhook_invalid_payload'),
            'errors' => $validator->errors()->toArray(),
        ], 400));
    }

    public function endpointIsKnown(): bool
    {
        return in_array($this->route('endpoint'), ArubaConfigurationService::WebhookEndpoints, true);
    }
}
