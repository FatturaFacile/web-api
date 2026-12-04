<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Application\Services\VoiceOAuthService;
use Modules\VoiceAssistants\Http\Controllers\Concerns\RespondsWithPages;
use Modules\VoiceAssistants\Http\Requests\AuthorizeOAuthRequest;
use Modules\VoiceAssistants\Http\Requests\OAuthTokenRequest;
use Modules\VoiceAssistants\Http\Requests\RedeemPairingRequest;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * OAuth 2.0 account linking for the voice platforms (Authorization Code Grant with PKCE S256 and refresh tokens). The signed-in user approves the link
 * in the web app; the platform exchanges the single-use code at the public token endpoint. The tokens are opaque and only open the voice endpoints.
 */
final class OAuthController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'cookieAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly VoiceOAuthService $oauth) {}

    #[OA\Get(path: '/api/v1/voice/oauth/setup', operationId: 'voiceOAuthSetup', summary: 'The values to enter in the Alexa, Google and mobile consoles to link accounts: endpoints, client ids, redirect URIs, PKCE method', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Setup instructions for every platform')])]
    public function setup(): JsonResponse
    {
        $web = (string) (config('app.frontend_url') ?: config('app.url'));

        return $this->successResponse([
            'platforms' => $this->oauth->setupInstructions($web, (string) config('app.url')),
            'webhooks' => [
                'alexa' => url('/api/v1/voice/webhooks/alexa'),
                'google_assistant' => url('/api/v1/voice/webhooks/google-assistant'),
                'intents_execute' => url('/api/v1/voice/intents/execute'),
                'audio_transcribe' => url('/api/v1/voice/audio/transcribe-and-execute'),
                'manifests' => url('/api/v1/voice/catalog/manifests'),
            ],
        ]);
    }

    #[OA\Post(path: '/api/v1/voice/oauth/authorize', operationId: 'voiceOAuthAuthorize', summary: 'The signed-in user approves the account linking asked by a voice platform; returns the redirect with the single-use code', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Redirect URL with the authorization code and the state'), new OA\Response(response: 422, description: 'Unknown client or redirect URI')])]
    public function grant(AuthorizeOAuthRequest $request, TenantContext $tenants): JsonResponse
    {
        $data = $request->validated();
        $granted = $this->oauth->authorize(
            $request->user(),
            (string) $tenants->getTenantId(),
            (string) $data['client_id'],
            (string) $data['redirect_uri'],
            $data['state'] ?? null,
            $data['code_challenge'] ?? null,
            (string) ($data['locale'] ?? config('voice_assistant.default_locale', 'it-CH')),
        );

        if ($granted === null) {
            return $this->problemDetailsResponse(__('voice_assistant.errors.oauth_client_title'), __('voice_assistant.errors.oauth_client'), Response::HTTP_UNPROCESSABLE_ENTITY);
        }

        return $this->successResponse($granted, __('voice_assistant.messages.oauth_authorized'));
    }

    #[OA\Post(path: '/api/v1/voice/oauth/token', operationId: 'voiceOAuthToken', summary: 'Token endpoint of the account linking: authorization_code with the PKCE verifier, and refresh_token (RFC 6749 answer)', security: [], tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'access_token, refresh_token, token_type, expires_in'), new OA\Response(response: 400, description: 'invalid_grant')])]
    public function token(OAuthTokenRequest $request): JsonResponse
    {
        $grant = (string) $request->input('grant_type');
        $tokens = $grant === 'refresh_token'
            ? $this->oauth->refresh($request->clientId(), $request->clientSecret(), (string) $request->input('refresh_token'))
            : $this->oauth->exchangeCode($request->clientId(), $request->clientSecret(), (string) $request->input('code'), (string) $request->input('redirect_uri'), $request->input('code_verifier'));

        if ($tokens === null) {
            return response()->json(['error' => 'invalid_grant', 'error_description' => __('voice_assistant.errors.oauth_invalid_grant')], Response::HTTP_BAD_REQUEST, ['Cache-Control' => 'no-store', 'Pragma' => 'no-cache']);
        }

        return response()->json([
            'access_token' => $tokens['access_token'],
            'refresh_token' => $tokens['refresh_token'],
            'token_type' => $tokens['token_type'],
            'expires_in' => $tokens['expires_in'],
        ], Response::HTTP_OK, ['Cache-Control' => 'no-store', 'Pragma' => 'no-cache']);
    }

    #[OA\Post(path: '/api/v1/voice/pairing/redeem', operationId: 'voicePairingRedeem', summary: 'A device without a login redeems a pairing code once and receives voice tokens that only open the device endpoint', security: [], tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Voice tokens of the new linking'), new OA\Response(response: 400, description: 'Invalid or expired code')])]
    public function redeem(RedeemPairingRequest $request, VoiceLinkingService $linkings): JsonResponse
    {
        $data = $request->validated();
        $linking = $linkings->redeemPairing((string) $data['code'], (string) $data['device_id'], $data['device_name'] ?? null);

        if ($linking === null) {
            return $this->problemDetailsResponse(__('voice_assistant.errors.pairing_title'), __('voice_assistant.errors.pairing_invalid'), Response::HTTP_BAD_REQUEST);
        }

        $tokens = $this->oauth->issueTokens($linking);

        return $this->successResponse([
            'linking_id' => $linking->id,
            'tenant_id' => $linking->tenant_id,
            'locale' => $linking->locale->value,
            'access_token' => $tokens['access_token'],
            'refresh_token' => $tokens['refresh_token'],
            'token_type' => $tokens['token_type'],
            'expires_in' => $tokens['expires_in'],
        ], __('voice_assistant.messages.pairing_redeemed'));
    }
}
