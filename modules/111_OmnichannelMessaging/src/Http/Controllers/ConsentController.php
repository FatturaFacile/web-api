<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\OmnichannelMessaging\Application\Services\ComplianceChecker;
use Modules\OmnichannelMessaging\Application\Services\ConsentService;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Requests\OptOutConsentRequest;
use Modules\OmnichannelMessaging\Http\Requests\StoreConsentRequest;
use Modules\OmnichannelMessaging\Http\Resources\ConsentResource;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;
use OpenApi\Attributes as OA;

/**
 * The consent register: what each phone number agreed to on WhatsApp, Telegram and SMS.
 */
final class ConsentController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly ConsentService $consents, private readonly ComplianceChecker $compliance) {}

    #[OA\Get(path: '/api/v1/omnichannel/consents', operationId: 'omnichannelConsentList', summary: 'Consents of the company, optionally for one phone number or contact', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Page of consents')])]
    public function index(Request $request): JsonResponse
    {
        $raw = $request->query('phone_e164');
        $phone = is_string($raw) && $raw !== '' ? ($this->compliance->normalizePhone($raw) ?? $raw) : null;
        $contact = $request->query('contact_id');
        $page = $this->consents->list($phone, is_string($contact) ? $contact : null, $this->perPage());

        return $this->pageResponse($page, ConsentResource::collection($page->getCollection())->resolve());
    }

    #[OA\Post(path: '/api/v1/omnichannel/consents', operationId: 'omnichannelConsentStore', summary: 'Record the opt-in of a phone number for a channel (a new opt-in lifts an earlier opt-out)', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Consent recorded'), new OA\Response(response: 422, description: 'Invalid phone number')])]
    public function store(StoreConsentRequest $request): JsonResponse
    {
        $data = $request->validated();
        $phone = $this->compliance->normalizePhone((string) $data['phone_e164']);

        if ($phone === null) {
            return $this->problemDetailsResponse(__('omnichannel_errors.recipient_phone_invalid'), __('omnichannel_errors.recipient_phone_invalid'), 422, null, null, ['phone_e164' => [__('omnichannel_errors.recipient_phone_invalid')]]);
        }

        $consent = $this->consents->record($phone, (string) $data['channel_type'], (bool) $data['utility_opt_in'], (bool) $data['marketing_opt_in'], (string) $data['consent_source'], isset($data['contact_id']) ? (string) $data['contact_id'] : null);

        return $this->successResponse(ConsentResource::make($consent), __('omnichannel_messages.consent_recorded'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/consents/{id}/opt-out', operationId: 'omnichannelConsentOptOut', summary: 'Opt a phone number out: every later send on that channel is blocked', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Consent updated')])]
    public function optOut(OptOutConsentRequest $request, string $id): JsonResponse
    {
        $consent = OmnichannelContactConsent::query()->findOrFail($id);
        $updated = $this->consents->optOut($consent->phone_e164, $consent->channel_type, $request->validated('reason'), 'operator', $consent->contact_id);

        return $this->successResponse(ConsentResource::make($updated), __('omnichannel_messages.consent_opted_out'));
    }
}
