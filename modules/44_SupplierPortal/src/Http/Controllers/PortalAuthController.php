<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Http\Controllers\Concerns\ResolvesPortalPrincipal;
use Modules\SupplierPortal\Http\Requests\PortalLoginRequest;
use Modules\SupplierPortal\Http\Requests\PortalSecondFactorRequest;
use Modules\SupplierPortal\Http\Requests\PortalTwoFactorRequest;
use Modules\SupplierPortal\Http\Requests\PortalVerifyRequest;
use Modules\SupplierPortal\Services\PortalAuthService;
use Modules\SupplierPortal\Services\PortalTwoFactorService;
use OpenApi\Attributes as OA;

/**
 * Passwordless login of the supplier portal users: request of a one-time code and magic link, first factor, second
 * factor, session information and logout, and the management of the second factor of the logged in user. The first
 * three endpoints are public and throttled; they never reveal whether an email address is known.
 */
final class PortalAuthController extends Controller
{
    use ResolvesPortalPrincipal;

    public function __construct(private readonly PortalAuthService $auth, private readonly PortalTwoFactorService $twoFactor) {}

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/login-request', operationId: 'supplierPortalLoginRequest', description: 'Sends a 6-digit code and a magic link, valid 10 minutes, to the email of an active or invited portal user. The answer is always the same, whether the address is known or not, and the number of codes per mailbox is limited.', summary: 'Ask for a login code', requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'email', type: 'string', format: 'email'),
        new OA\Property(property: 'tenant_id', type: 'string', format: 'uuid', nullable: true),
    ])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Always the same answer', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function loginRequest(PortalLoginRequest $request): JsonResponse
    {
        $this->auth->requestLogin((string) $request->validated('email'), $request->validated('tenant_id'), $request->ip(), $request->userAgent());

        return response()->json(['data' => ['status' => 'CODE_SENT_IF_ACCOUNT_EXISTS', 'expires_in_seconds' => (int) config('supplier_qualification.login.code_ttl_minutes') * 60]]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/verify', operationId: 'supplierPortalLoginVerify', description: 'First factor: the 6-digit code with the email, or the token of the magic link. A code works once, dies after 5 wrong attempts and expires after 10 minutes. Returns the bearer session token (status AUTHENTICATED) or, when the user has a second factor, a pending state (status SECOND_FACTOR_REQUIRED) with the token to send to /auth/second-factor.', summary: 'Verify the login code or link', requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'email', type: 'string', format: 'email', nullable: true),
        new OA\Property(property: 'code', type: 'string', nullable: true),
        new OA\Property(property: 'token', type: 'string', nullable: true),
    ])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Authenticated or second factor required', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function verify(PortalVerifyRequest $request): JsonResponse
    {
        $token = $request->validated('token');

        $result = $token !== null
            ? $this->auth->verifyLink((string) $token, $request->ip(), $request->userAgent())
            : $this->auth->verifyCode((string) $request->validated('email'), (string) $request->validated('code'), $request->ip(), $request->userAgent());

        return response()->json(['data' => $result]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/second-factor', operationId: 'supplierPortalLoginSecondFactor', description: 'Second factor of a login: the code of the authenticator app (TOTP) or the code sent by email. Returns the bearer session token.', summary: 'Verify the second factor', requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'second_factor_token', type: 'string'),
        new OA\Property(property: 'code', type: 'string'),
    ])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Authenticated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function secondFactor(PortalSecondFactorRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->auth->verifySecondFactor((string) $request->validated('second_factor_token'), (string) $request->validated('code'), $request->ip(), $request->userAgent())]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/auth/session', operationId: 'supplierPortalSession', description: 'Who is logged in: the portal user (null with the legacy supplier token), the supplier and how the request was authenticated (session or token).', summary: 'Session information', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Session', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function session(Request $request): JsonResponse
    {
        $supplier = $this->portalSupplier($request);
        $user = $request->attributes->get('portalUser');
        $session = $this->portalSession($request);

        return response()->json(['data' => [
            'auth_method' => $session === null ? 'token' : 'session',
            'user' => $user === null ? null : $this->auth->profile($user),
            'supplier' => ['id' => (string) $supplier->id, 'company_name' => (string) $supplier->company_name, 'tenant_id' => (string) $supplier->tenant_id],
            'session' => $session === null ? null : ['expires_at' => $session->expires_at->toIso8601String(), 'two_factor_verified' => $session->two_factor_verified],
        ]]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/logout', operationId: 'supplierPortalLogout', description: 'Ends the bearer session of the request.', summary: 'Log out', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Logged out', content: new OA\JsonContent(properties: [new OA\Property(property: 'logged_out', type: 'boolean')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function logout(Request $request): JsonResponse
    {
        $this->portalUser($request);
        $session = $this->portalSession($request) ?? throw SupplierQualificationException::forbidden('portal_user_required');
        $this->auth->logout($session);

        return response()->json(['logged_out' => true]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/2fa/setup', operationId: 'supplierPortalTwoFactorSetup', description: 'Starts the setup of the second factor: for totp a new secret and otpauth URI to scan in an authenticator app, for email a code sent to the address of the user. Nothing is active until /auth/2fa/enable confirms a code.', summary: 'Start the second factor setup', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'method', type: 'string', enum: ['totp', 'email'])])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Setup started', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function twoFactorSetup(PortalTwoFactorRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->twoFactor->begin($this->portalUser($request), (string) $request->validated('method'), $request->ip())]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/2fa/enable', operationId: 'supplierPortalTwoFactorEnable', description: 'Confirms the setup with a code of the factor and turns the second factor on; the other sessions of the user end.', summary: 'Enable the second factor', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'method', type: 'string', enum: ['totp', 'email']), new OA\Property(property: 'code', type: 'string')])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Enabled', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function twoFactorEnable(PortalTwoFactorRequest $request): JsonResponse
    {
        $user = $this->portalUser($request);
        $this->twoFactor->enable($user, (string) $request->validated('method'), (string) $request->validated('code'), $this->portalSession($request)?->id);

        return response()->json(['data' => $this->auth->profile($user->refresh())]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/2fa/send-code', operationId: 'supplierPortalTwoFactorSendCode', description: 'Mails the code needed to disable the email second factor.', summary: 'Send the code to disable the email second factor', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Code sent', content: new OA\JsonContent(properties: [new OA\Property(property: 'sent', type: 'boolean')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function twoFactorSendCode(Request $request): JsonResponse
    {
        $this->twoFactor->sendDisableCode($this->portalUser($request), $request->ip());

        return response()->json(['sent' => true]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/2fa/disable', operationId: 'supplierPortalTwoFactorDisable', description: 'Turns the second factor off after a valid code of the factor (the authenticator app code, or the email code requested with /auth/2fa/send-code).', summary: 'Disable the second factor', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'code', type: 'string')])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Disabled', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function twoFactorDisable(PortalTwoFactorRequest $request): JsonResponse
    {
        $user = $this->portalUser($request);
        $this->twoFactor->disable($user, (string) $request->validated('code'), $this->portalSession($request)?->id);

        return response()->json(['data' => $this->auth->profile($user->refresh())]);
    }
}
