<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CertifiedMailNlpGateway\Application\Services\AccountService;
use Modules\CertifiedMailNlpGateway\Application\Services\SyncService;
use Modules\CertifiedMailNlpGateway\Http\Controllers\Concerns\InteractsWithCertifiedMail;
use Modules\CertifiedMailNlpGateway\Http\Requests\SaveAccountRequest;
use Modules\CertifiedMailNlpGateway\Http\Resources\AccountResource;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use OpenApi\Attributes as OA;

/**
 * Certified mailboxes: Italian PEC / REM accounts and Swiss IncaMail / PrivaSphere accounts.
 */
final class AccountController extends Controller
{
    use ApiResponse;
    use InteractsWithCertifiedMail;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/certified-mail/presets', operationId: 'certifiedMailPresets', summary: 'Mailbox presets of the setup wizard (PEC providers, IncaMail, PrivaSphere)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Presets')])]
    public function presets(AccountService $service): JsonResponse
    {
        Gate::authorize('viewAny', CertifiedMailAccount::class);

        $presets = [];

        foreach ($service->presets() as $code => $preset) {
            $presets[] = ['code' => $code, 'label' => $code] + $preset;
        }

        return $this->successResponse($presets, $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/certified-mail/accounts', operationId: 'certifiedMailAccountsIndex', summary: 'Certified mailboxes of the company', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Accounts')])]
    public function index(AccountService $service): JsonResponse
    {
        Gate::authorize('viewAny', CertifiedMailAccount::class);

        return $this->successResponse(AccountResource::collection($service->list()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/accounts', operationId: 'certifiedMailAccountsStore', summary: 'Add a certified mailbox (PEC / REM, IncaMail, PrivaSphere)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 201, description: 'Account')])]
    public function store(SaveAccountRequest $request, AccountService $service): JsonResponse
    {
        Gate::authorize('create', CertifiedMailAccount::class);

        return $this->createdResponse(new AccountResource($service->create($request->validated(), $this->userId())), $this->message('account_saved'));
    }

    #[OA\Get(path: '/api/v1/certified-mail/accounts/{id}', operationId: 'certifiedMailAccountsShow', summary: 'A certified mailbox', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Account')])]
    public function show(string $id, AccountService $service): JsonResponse
    {
        $account = $service->find($id);
        Gate::authorize('view', $account);

        return $this->successResponse(new AccountResource($account), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/certified-mail/accounts/{id}', operationId: 'certifiedMailAccountsUpdate', summary: 'Change a certified mailbox (secrets left out are kept)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Account')])]
    public function update(SaveAccountRequest $request, string $id, AccountService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AccountResource($service->update($id, $request->validated(), $this->userId())), $this->message('account_saved'));
    }

    #[OA\Delete(path: '/api/v1/certified-mail/accounts/{id}', operationId: 'certifiedMailAccountsDestroy', summary: 'Remove a certified mailbox (its messages stay)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, AccountService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('account_deleted'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/accounts/{id}/test-connection', operationId: 'certifiedMailAccountsTest', summary: 'Test the connection and the login of a mailbox', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Result')])]
    public function test(string $id, AccountService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $service->test($id);

        return $this->successResponse(['ok' => $result->ok, 'message' => __('certified_mail.'.($result->ok ? 'connection.' : 'errors.').$result->messageKey), 'details' => (object) $result->details], $this->message('connection_tested'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/accounts/{id}/sync', operationId: 'certifiedMailAccountsSync', summary: 'Read the new certified messages of a mailbox now', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function sync(string $id, AccountService $service, SyncService $sync): JsonResponse
    {
        $account = $service->find($id);
        Gate::authorize('update', $account);
        $summary = $sync->sync($account);

        return $this->successResponse($summary, $this->message('synced'));
    }
}
