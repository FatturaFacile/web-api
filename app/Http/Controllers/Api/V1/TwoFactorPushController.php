<?php

declare(strict_types=1);

namespace App\Http\Controllers\Api\V1;

use App\Enums\Auth\AuthProblem;
use App\Http\Controllers\Controller;
use App\Http\Requests\Auth\DecidePushApprovalRequest;
use App\Http\Requests\Auth\EnablePushApprovalRequest;
use App\Http\Requests\Auth\PushApprovalStatusRequest;
use App\Http\Requests\Auth\TwoFactorChallengeTokenRequest;
use App\Http\Responses\ApiResponse;
use App\Models\PushApprovalRequest;
use App\Models\User;
use App\Services\Auth\PushApprovals;
use App\Services\Auth\RegistrationAudit;
use App\Services\Auth\TwoFactorAuthentication;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The mobile push approval second factor (Mod 114). The signed-in user enables it on a registered mobile device and
 * answers the pending sign-ins from the phone; the login screen opens a request and polls it, both named by the login
 * challenge token (the same helpers as the email and SMS codes).
 */
class TwoFactorPushController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly PushApprovals $approvals,
        private readonly TwoFactorAuthentication $twoFactor,
        private readonly RegistrationAudit $audit,
    ) {}

    #[OA\Post(
        path: '/api/v1/auth/two-factor/push/enable',
        operationId: 'twoFactorPushEnable',
        description: 'Lets a registered mobile device of the user (with a push token) approve sign-ins. The device is named by the device_id it registered with.',
        summary: 'Enable push approval on a device',
        security: [['bearerAuth' => []]],
        tags: ['Authentication'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['device_id'], properties: [new OA\Property(property: 'device_id', type: 'string')])),
        responses: [
            new OA\Response(response: 200, description: 'Enabled', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 404, description: 'Unknown, revoked or push-less device', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function enable(EnablePushApprovalRequest $request): JsonResponse
    {
        $user = $this->user($request);

        if (! $this->approvals->enable($user, (string) $request->validated('device_id'))) {
            return $this->problemDetailsResponse(
                title: __('two_factor.errors.push_device_unknown_title'),
                detail: __('two_factor.errors.push_device_unknown_detail'),
                status: Response::HTTP_NOT_FOUND,
            );
        }

        $this->twoFactor->ensureRecoveryCodes($user);
        $this->audit->record(RegistrationAudit::TWO_FACTOR_PUSH_ENABLED, (string) $user->id, [], $request->attributes->get('tenant_id'));

        return $this->successResponse(data: ['push_enabled' => true], message: __('two_factor.messages.push_enabled'));
    }

    #[OA\Delete(
        path: '/api/v1/auth/two-factor/push',
        operationId: 'twoFactorPushDisable',
        description: 'Stops every device of the user from approving sign-ins.',
        summary: 'Disable push approval',
        security: [['bearerAuth' => []]],
        tags: ['Authentication'],
        responses: [new OA\Response(response: 200, description: 'Disabled', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function disable(Request $request): JsonResponse
    {
        $user = $this->user($request);
        $this->approvals->disable($user);
        $this->audit->record(RegistrationAudit::TWO_FACTOR_PUSH_DISABLED, (string) $user->id, [], $request->attributes->get('tenant_id'));

        return $this->successResponse(data: ['push_enabled' => false], message: __('two_factor.messages.push_disabled'));
    }

    #[OA\Get(
        path: '/api/v1/auth/two-factor/push/pending',
        operationId: 'twoFactorPushPending',
        description: 'The sign-ins waiting for the approval of the signed-in user (called by the mobile app when a push arrives): id, expiry and tenant. The number to choose is shown on the sign-in screen, never returned here.',
        summary: 'Pending push approvals',
        security: [['bearerAuth' => []]],
        tags: ['Authentication'],
        responses: [new OA\Response(response: 200, description: 'The pending requests', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function pending(Request $request): JsonResponse
    {
        $items = $this->approvals->pending($this->user($request))->map(fn (PushApprovalRequest $item): array => [
            'id' => $item->id,
            'tenant_id' => $item->tenant_id,
            'created_at' => $item->created_at?->toIso8601String(),
            'expires_at' => $item->expires_at->toIso8601String(),
        ])->values()->all();

        return $this->successResponse(data: $items, message: __('two_factor.messages.push_pending'));
    }

    #[OA\Post(
        path: '/api/v1/auth/two-factor/push/{id}/decision',
        operationId: 'twoFactorPushDecide',
        description: 'Approves (with the two-digit number shown on the sign-in screen) or denies a pending sign-in. Three wrong numbers deny the request.',
        summary: 'Answer a push approval',
        security: [['bearerAuth' => []]],
        tags: ['Authentication'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['approve'], properties: [
            new OA\Property(property: 'approve', type: 'boolean'),
            new OA\Property(property: 'number', type: 'integer', minimum: 10, maximum: 99, nullable: true),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Answered', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 404, description: 'Unknown, expired or already answered', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Wrong number or validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function decide(DecidePushApprovalRequest $request, string $id): JsonResponse
    {
        $user = $this->user($request);
        $number = $request->validated('number');
        $outcome = $this->approvals->decide($user, $id, (bool) $request->validated('approve'), $number === null ? null : (int) $number);

        if ($outcome === 'unknown') {
            return $this->problemDetailsResponse(
                title: __('two_factor.errors.push_request_unknown_title'),
                detail: __('two_factor.errors.push_request_unknown_detail'),
                status: Response::HTTP_NOT_FOUND,
            );
        }

        if ($outcome === 'wrong_number') {
            return $this->problemDetailsResponse(
                title: __('two_factor.errors.push_wrong_number_title'),
                detail: __('two_factor.errors.push_wrong_number_detail'),
                status: Response::HTTP_UNPROCESSABLE_ENTITY,
                type: AuthProblem::TwoFactorCodeInvalid->value,
            );
        }

        return $this->successResponse(data: ['outcome' => $outcome], message: __('two_factor.messages.push_answered'));
    }

    #[OA\Post(
        path: '/api/v1/auth/two-factor/challenge/push',
        operationId: 'twoFactorChallengePush',
        description: 'Opens the push approval of a login challenge and notifies the mobile devices of the user. Returns the request id to poll and the two-digit number the user must choose on the phone.',
        summary: 'Ask the phone to approve a login',
        tags: ['Authentication'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['challenge_token'], properties: [new OA\Property(property: 'challenge_token', type: 'string')])),
        responses: [
            new OA\Response(response: 200, description: 'Request opened', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 401, description: 'Challenge expired or unknown', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 409, description: 'The user has no push device', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        ]
    )]
    public function challenge(TwoFactorChallengeTokenRequest $request): JsonResponse
    {
        $token = (string) $request->validated('challenge_token');
        $challenge = $this->twoFactor->findChallenge($token);
        $user = $challenge === null ? null : User::query()->find($challenge['user_id']);

        if ($challenge === null || $user === null) {
            return $this->invalidChallenge();
        }

        if (! $this->approvals->isEnabled($user)) {
            return $this->problemDetailsResponse(
                title: __('two_factor.errors.method_unavailable_title'),
                detail: __('two_factor.errors.method_unavailable_detail'),
                status: Response::HTTP_CONFLICT,
                type: AuthProblem::TwoFactorMethodUnavailable->value,
            );
        }

        $approval = $this->approvals->request($user, $challenge['tenant_id'], $token);

        return $this->successResponse(
            data: [
                'request_id' => $approval->id,
                'number' => $approval->match_number,
                'expires_in' => max(0, (int) now()->diffInSeconds($approval->expires_at, false)),
            ],
            message: __('two_factor.messages.push_requested'),
        );
    }

    #[OA\Post(
        path: '/api/v1/auth/two-factor/challenge/push/status',
        operationId: 'twoFactorChallengePushStatus',
        description: 'The state of the push approval of a login challenge: pending, approved, denied or expired. When approved, send {push: {request_id}} to /auth/two-factor-challenge.',
        summary: 'Poll a push approval',
        tags: ['Authentication'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['challenge_token', 'request_id'], properties: [
            new OA\Property(property: 'challenge_token', type: 'string'),
            new OA\Property(property: 'request_id', type: 'string', format: 'uuid'),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'The state', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 401, description: 'Challenge expired or unknown', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        ]
    )]
    public function status(PushApprovalStatusRequest $request): JsonResponse
    {
        $token = (string) $request->validated('challenge_token');
        $challenge = $this->twoFactor->findChallenge($token);
        $user = $challenge === null ? null : User::query()->find($challenge['user_id']);
        $approval = $user === null ? null : $this->approvals->find($user, (string) $request->validated('request_id'), $token);

        if ($challenge === null || $approval === null) {
            return $this->invalidChallenge();
        }

        return $this->successResponse(data: ['status' => $this->approvals->state($approval)], message: __('two_factor.messages.push_status'));
    }

    private function user(Request $request): User
    {
        /** @var User $user */
        $user = $request->user();

        return $user;
    }

    private function invalidChallenge(): JsonResponse
    {
        return $this->problemDetailsResponse(
            title: __('two_factor.errors.challenge_invalid_title'),
            detail: __('two_factor.errors.challenge_invalid_detail'),
            status: Response::HTTP_UNAUTHORIZED,
            type: AuthProblem::TwoFactorChallengeInvalid->value,
        );
    }
}
