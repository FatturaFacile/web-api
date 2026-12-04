<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\VoiceAssistants\Application\Commands\LinkVoiceAssistantAccountCommand;
use Modules\VoiceAssistants\Application\Commands\RevokeVoiceAssistantAccountCommand;
use Modules\VoiceAssistants\Application\Commands\SetOrUpdateVoicePinCommand;
use Modules\VoiceAssistants\Application\Handlers\LinkVoiceAssistantAccountHandler;
use Modules\VoiceAssistants\Application\Handlers\RevokeVoiceAssistantAccountHandler;
use Modules\VoiceAssistants\Application\Handlers\SetOrUpdateVoicePinHandler;
use Modules\VoiceAssistants\Application\Queries\GetVoiceAssistantLinkingsQuery;
use Modules\VoiceAssistants\Application\Services\VoiceActorScope;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Http\Controllers\Concerns\RespondsWithPages;
use Modules\VoiceAssistants\Http\Requests\PairingCodeRequest;
use Modules\VoiceAssistants\Http\Requests\SetVoicePinRequest;
use Modules\VoiceAssistants\Http\Requests\StoreLinkingRequest;
use Modules\VoiceAssistants\Http\Requests\UpdateLinkingRequest;
use Modules\VoiceAssistants\Http\Resources\LinkingResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpKernel\Exception\AccessDeniedHttpException;

/**
 * The voice surfaces linked to users, their personal Voice PIN and the intents each link allows. A user manages their own links; a voice administrator
 * (module "voice_assistant_admin") sees and revokes those of the whole company, but never sets the PIN of another person.
 */
final class LinkingController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'cookieAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly VoiceActorScope $scope) {}

    #[OA\Get(path: '/api/v1/voice/linkings', operationId: 'voiceLinkingList', summary: 'Voice surfaces linked to the user (all of the company for a voice administrator)', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Page of linkings')])]
    public function index(Request $request, GetVoiceAssistantLinkingsQuery $query): JsonResponse
    {
        $user = $request->user();
        $page = $query->handle($request->query(), $this->perPage(50), (string) $user?->id, $user !== null && $this->scope->isAdmin($user));

        return $this->pageResponse($page, LinkingResource::collection(collect($page->items()))->resolve());
    }

    #[OA\Post(path: '/api/v1/voice/linkings', operationId: 'voiceLinkingCreate', summary: 'Link a voice surface (Siri Shortcuts, App Actions, in-app console) to the signed-in user', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 201, description: 'Linking created or renewed'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(StoreLinkingRequest $request, LinkVoiceAssistantAccountHandler $handler, TenantContext $tenants): JsonResponse
    {
        $data = $request->validated();

        $linking = $handler->handle(new LinkVoiceAssistantAccountCommand(
            user: $request->user(),
            tenantId: (string) $tenants->getTenantId(),
            platform: VoicePlatform::from((string) $data['voice_platform']),
            locale: VoiceLocale::from((string) $data['locale']),
            displayName: $data['display_name'] ?? null,
            deviceFingerprint: $data['device_fingerprint'] ?? null,
            allowedIntents: $data['allowed_voice_intents'] ?? null,
        ));

        return $this->createdResponse(LinkingResource::make($linking), __('voice_assistant.messages.linking_created'));
    }

    #[OA\Get(path: '/api/v1/voice/linkings/{id}', operationId: 'voiceLinkingShow', summary: 'One linking', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The linking'), new OA\Response(response: 403, description: 'Not yours'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(Request $request, string $id): JsonResponse
    {
        return $this->successResponse(LinkingResource::make($this->scope->linking($id, $request->user(), 'read')));
    }

    #[OA\Patch(path: '/api/v1/voice/linkings/{id}', operationId: 'voiceLinkingUpdate', summary: 'Change the locale, the name or the allowed intents of a linking', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Linking updated'), new OA\Response(response: 422, description: 'Validation error')])]
    public function update(UpdateLinkingRequest $request, string $id, VoiceLinkingService $linkings): JsonResponse
    {
        $linking = $this->scope->linking($id, $request->user());
        $data = $request->validated();

        $linking = $linkings->updateSettings(
            $linking,
            array_key_exists('allowed_voice_intents', $data) ? $data['allowed_voice_intents'] : null,
            isset($data['locale']) ? VoiceLocale::from((string) $data['locale']) : null,
            $data['display_name'] ?? null,
            (string) $request->user()?->id,
        );

        return $this->successResponse(LinkingResource::make($linking), __('voice_assistant.messages.linking_updated'));
    }

    #[OA\Delete(path: '/api/v1/voice/linkings/{id}', operationId: 'voiceLinkingRevoke', summary: 'Unlink a voice surface: its tokens stop working at once', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Linking revoked')])]
    public function destroy(Request $request, string $id, RevokeVoiceAssistantAccountHandler $handler): JsonResponse
    {
        $linking = $this->scope->linking($id, $request->user());
        $handler->handle(new RevokeVoiceAssistantAccountCommand($linking, (string) $request->user()?->id));

        return $this->successResponse(null, __('voice_assistant.messages.linking_revoked'));
    }

    #[OA\Put(path: '/api/v1/voice/linkings/{id}/pin', operationId: 'voiceLinkingSetPin', summary: 'Set or change the personal Voice PIN (4 to 6 digits, stored only as a hash)', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'PIN saved'), new OA\Response(response: 422, description: 'Validation error')])]
    public function setPin(SetVoicePinRequest $request, string $id, SetOrUpdateVoicePinHandler $handler): JsonResponse
    {
        $linking = $this->scope->linking($id, $request->user());

        if ((string) $linking->user_id !== (string) $request->user()?->id) {
            throw new AccessDeniedHttpException(__('voice_assistant.errors.pin_owner_only'));
        }

        $linking = $handler->handle(new SetOrUpdateVoicePinCommand($linking, (string) $request->validated('pin')));

        return $this->successResponse(LinkingResource::make($linking), __('voice_assistant.messages.pin_saved'));
    }

    #[OA\Delete(path: '/api/v1/voice/linkings/{id}/pin', operationId: 'voiceLinkingResetPin', summary: 'Reset the Voice PIN (removes it and clears a lockout): the sensitive intents stay blocked until a new one is set', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'PIN removed')])]
    public function resetPin(Request $request, string $id, SetOrUpdateVoicePinHandler $handler): JsonResponse
    {
        $linking = $this->scope->linking($id, $request->user());
        $linking = $handler->handle(new SetOrUpdateVoicePinCommand($linking, null));

        return $this->successResponse(LinkingResource::make($linking), __('voice_assistant.messages.pin_reset'));
    }

    #[OA\Post(path: '/api/v1/voice/linkings/pairing-code', operationId: 'voiceLinkingPairingCode', summary: 'A short pairing code and deep link (for a QR code) that links a phone or a device', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 201, description: 'Pairing code, valid for ten minutes')])]
    public function pairingCode(PairingCodeRequest $request, VoiceLinkingService $linkings, TenantContext $tenants): JsonResponse
    {
        $data = $request->validated();
        $pairing = $linkings->createPairing(
            $request->user(),
            (string) $tenants->getTenantId(),
            VoicePlatform::from((string) $data['voice_platform']),
            VoiceLocale::from((string) $data['locale']),
        );

        return $this->createdResponse($pairing, __('voice_assistant.messages.pairing_created'));
    }
}
