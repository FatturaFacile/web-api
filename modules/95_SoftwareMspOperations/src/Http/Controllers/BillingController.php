<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\BillingService;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\GenerateRecurringRequest;
use Modules\SoftwareMspOperations\Http\Requests\InvoiceLinesRequest;
use Modules\SoftwareMspOperations\Http\Resources\BillingLineResource;
use Modules\SoftwareMspOperations\Models\MspBillingLine;
use OpenApi\Attributes as OA;

/**
 * Lines staged for the customer invoice (recurring seat fees, pro-rata adjustments, SLA credits) and their hand-over to the invoicing module.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/billing/pending-lines', operationId: 'mspBillingPendingLines', summary: 'Pending billing lines grouped by customer', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Groups')])]
    public function pending(BillingService $billing): JsonResponse
    {
        Gate::authorize('viewAny', MspBillingLine::class);
        $groups = array_map(static fn (array $group): array => [
            'customer_id' => $group['customer_id'],
            'customer_name' => ContactName::of($group['customer']),
            'currency' => $group['currency'],
            'total_net' => (float) $group['total_net'],
            'lines' => BillingLineResource::collection($group['lines'])->resolve(),
        ], $billing->pendingGroups());

        return $this->listed($groups);
    }

    #[OA\Get(path: '/api/v1/msp/billing/lines', operationId: 'mspBillingLinesIndex', summary: 'Billing lines', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Lines')])]
    public function lines(BillingService $billing): JsonResponse
    {
        Gate::authorize('viewAny', MspBillingLine::class);
        $page = $billing->search($this->filters(), $this->perPage());

        return $this->listed(BillingLineResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/billing/generate-recurring', operationId: 'mspBillingGenerateRecurring', summary: 'Stage the recurring seat fees of the due billing periods', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Lines staged')])]
    public function generate(GenerateRecurringRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('create', MspBillingLine::class);
        $asOf = $request->validated('as_of');
        $staged = $subscriptions->generateRecurring($asOf !== null ? CarbonImmutable::parse((string) $asOf) : null, $this->userId());

        return $this->successResponse(['staged' => $staged], $this->message('recurring_staged'));
    }

    #[OA\Post(path: '/api/v1/msp/billing/invoices', operationId: 'mspBillingInvoices', summary: 'Draft the invoice of the pending lines of a customer', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Draft invoice')])]
    public function invoice(InvoiceLinesRequest $request, BillingService $billing): JsonResponse
    {
        Gate::authorize('create', MspBillingLine::class);
        $data = $request->validated();

        return $this->createdResponse($billing->invoiceCustomer((string) $data['customer_id'], $data['line_ids'] ?? null, $this->userId()), $this->message('invoice_drafted'));
    }
}
