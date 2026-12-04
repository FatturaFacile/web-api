<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Queries\VerifyEbillRecipientSubscriptionQuery;
use Modules\PagoPaEbillHub\Application\Services\EbillRecipientDirectoryService;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\LookupRecipientRequest;
use Modules\PagoPaEbillHub\Http\Resources\EbillSubscriptionResource;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;
use OpenApi\Attributes as OA;

/**
 * Recipient discovery in the eBill directory and the cached subscriptions of the customers.
 */
final class EbillRecipientController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/ebill/recipients', operationId: 'ebillRecipientsIndex', summary: 'Cached subscriptions (filter by customer_id, biller_profile_id, subscription_status)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Subscriptions')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', EbillRecipientSubscription::class);
        $filters = $this->filters();
        $query = EbillRecipientSubscription::query()->orderByDesc('last_verified_at');

        foreach (['customer_id', 'biller_profile_id', 'subscription_status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        return $this->paged($query->paginate($this->perPage()), EbillSubscriptionResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/recipients/lookup', operationId: 'ebillRecipientsLookup', summary: 'Ask the recipient directory (by customer, e-mail, UID or eBill account id) and cache the answer', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Subscription')])]
    public function lookup(LookupRecipientRequest $request, EbillRecipientDirectoryService $directory): JsonResponse
    {
        Gate::authorize('create', EbillRecipientSubscription::class);
        $data = $request->validated();

        $subscription = $directory->verify(new VerifyEbillRecipientSubscriptionQuery(
            (string) $data['biller_profile_id'],
            $data['customer_id'] ?? null,
            $data['email'] ?? null,
            $data['uid'] ?? null,
            $data['ebill_account_id'] ?? null,
            (bool) ($data['force_refresh'] ?? false),
        ));

        return $this->successResponse(new EbillSubscriptionResource($subscription), $this->message('recipient_verified'));
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/recipients/by-customer/{customerId}', operationId: 'ebillRecipientsByCustomer', summary: 'The subscriptions of a customer towards the billers of the group', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Subscriptions')])]
    public function byCustomer(string $customerId): JsonResponse
    {
        Gate::authorize('viewAny', EbillRecipientSubscription::class);

        return $this->successResponse(EbillSubscriptionResource::collection(EbillRecipientSubscription::query()->where('customer_id', $customerId)->orderByDesc('last_verified_at')->get()), $this->message('loaded'));
    }
}
