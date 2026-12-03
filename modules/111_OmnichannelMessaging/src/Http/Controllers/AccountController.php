<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\OmnichannelMessaging\Application\Queries\ListOmnichannelAccountsQuery;
use Modules\OmnichannelMessaging\Application\Services\AccountService;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Requests\StoreAccountRequest;
use Modules\OmnichannelMessaging\Http\Requests\TestConnectionRequest;
use Modules\OmnichannelMessaging\Http\Requests\UpdateAccountRequest;
use Modules\OmnichannelMessaging\Http\Resources\AccountResource;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Channel accounts of the company: WhatsApp Cloud API numbers, Telegram bots and SMS gateways. Managers only (module "omnichannel_admin").
 */
final class AccountController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly AccountService $accounts) {}

    #[OA\Get(path: '/api/v1/omnichannel/accounts', operationId: 'omnichannelAccountList', summary: 'Messaging accounts of the company (secrets are never returned)', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Page of accounts')])]
    public function index(Request $request, ListOmnichannelAccountsQuery $query): JsonResponse
    {
        $page = $query->handle($request->query(), $this->perPage(50));

        return $this->pageResponse($page, AccountResource::collection($page->getCollection())->resolve());
    }

    #[OA\Post(path: '/api/v1/omnichannel/accounts', operationId: 'omnichannelAccountCreate', summary: 'Connect a messaging account and provision its standard templates', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 201, description: 'Account created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(StoreAccountRequest $request): JsonResponse
    {
        $account = $this->accounts->create($request->validated(), (string) $request->user()?->id);

        return $this->createdResponse(AccountResource::make($account), __('omnichannel_messages.account_created'));
    }

    #[OA\Get(path: '/api/v1/omnichannel/accounts/{id}', operationId: 'omnichannelAccountShow', summary: 'One messaging account', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The account'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(AccountResource::make(OmnichannelMessagingAccount::query()->findOrFail($id)));
    }

    #[OA\Put(path: '/api/v1/omnichannel/accounts/{id}', operationId: 'omnichannelAccountUpdate', summary: 'Update a messaging account (an empty credential keeps the stored secret)', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Account updated'), new OA\Response(response: 422, description: 'Validation error')])]
    public function update(UpdateAccountRequest $request, string $id): JsonResponse
    {
        $account = $this->accounts->update(OmnichannelMessagingAccount::query()->findOrFail($id), $request->validated(), (string) $request->user()?->id);

        return $this->successResponse(AccountResource::make($account), __('omnichannel_messages.account_updated'));
    }

    #[OA\Delete(path: '/api/v1/omnichannel/accounts/{id}', operationId: 'omnichannelAccountDelete', summary: 'Remove a messaging account (the history stays)', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Account removed')])]
    public function destroy(string $id): JsonResponse
    {
        $this->accounts->delete(OmnichannelMessagingAccount::query()->findOrFail($id));

        return $this->successResponse(null, __('omnichannel_messages.account_deleted'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/accounts/{id}/test-connection', operationId: 'omnichannelAccountTestConnection', summary: 'Check the credentials at the provider (and register the Telegram webhook on request)', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Outcome of the check: ok and message')])]
    public function testConnection(TestConnectionRequest $request, string $id): JsonResponse
    {
        $result = $this->accounts->testConnection(OmnichannelMessagingAccount::query()->findOrFail($id), (bool) $request->boolean('register_webhook'));

        return $this->successResponse($result, $result['message'], Response::HTTP_OK);
    }
}
