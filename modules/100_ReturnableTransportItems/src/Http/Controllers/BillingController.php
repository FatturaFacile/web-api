<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Contact;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Services\DemurrageBillingService;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\BillingRunRequest;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Resources\BillingResource;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use OpenApi\Attributes as OA;

/**
 * Demurrage and buyout billing: preview of a run with the day-by-day calculation, draft billings, approval, cancellation and the draft sales invoice.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/billings', operationId: 'rtiBillingsIndex', summary: 'Demurrage and buyout billings', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Billings')])]
    public function index(ListFilterRequest $request, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDemurrageBilling::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), BillingResource::class);
    }

    #[OA\Post(path: '/api/v1/rti/billings/preview', operationId: 'rtiBillingsPreview', summary: 'Preview of the monthly run: lines with days held, free days deducted (FIFO) and billable days; nothing is written', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(BillingRunRequest $request, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDemurrageBilling::class);
        $data = $request->validated();
        $groups = $service->preview(Carbon::parse($data['period_start']), Carbon::parse($data['period_end']), $this->counterparty($data), $data['counterparty_id'] ?? null);
        $names = Contact::query()->whereIn('id', array_column($groups, 'counterparty_id'))->get()->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->getKey() => (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name))]);
        $groups = array_map(static fn (array $group): array => $group + ['counterparty_name' => $names[$group['counterparty_id']] ?? ''], $groups);

        return $this->successResponse(['period_start' => $data['period_start'], 'period_end' => $data['period_end'], 'groups' => $groups, 'total_by_currency' => $this->totals($groups)], $this->message('billing_previewed'));
    }

    #[OA\Post(path: '/api/v1/rti/billings/generate', operationId: 'rtiBillingsGenerate', summary: 'Generate the draft billings of the period (one per counterparty and currency)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Draft billings')])]
    public function generate(BillingRunRequest $request, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('create', RtiDemurrageBilling::class);
        $data = $request->validated();
        $billings = $service->generate(Carbon::parse($data['period_start']), Carbon::parse($data['period_end']), $this->counterparty($data), $data['counterparty_id'] ?? null);
        $this->named($billings);

        return $this->createdResponse(BillingResource::collection($billings), $this->message('billing_generated'));
    }

    #[OA\Get(path: '/api/v1/rti/billings/{id}', operationId: 'rtiBillingsShow', summary: 'A billing with its lines', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Billing')])]
    public function show(string $id, DemurrageBillingService $service): JsonResponse
    {
        $billing = $service->find($id);
        Gate::authorize('view', $billing);
        $this->named([$billing]);

        return $this->successResponse(new BillingResource($billing), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/rti/billings/{id}/approve', operationId: 'rtiBillingsApprove', summary: 'Approve a draft billing', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Billing')])]
    public function approve(string $id, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $billing = $service->approve($id, $this->userId());
        $this->named([$billing]);

        return $this->successResponse(new BillingResource($billing), $this->message('billing_approved'));
    }

    #[OA\Post(path: '/api/v1/rti/billings/{id}/cancel', operationId: 'rtiBillingsCancel', summary: 'Cancel a billing that was not invoiced; what it billed is released for the next run', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Billing')])]
    public function cancel(string $id, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $billing = $service->cancel($id);
        $this->named([$billing]);

        return $this->successResponse(new BillingResource($billing), $this->message('billing_cancelled'));
    }

    #[OA\Post(path: '/api/v1/rti/billings/{id}/invoice', operationId: 'rtiBillingsInvoice', summary: 'Convert an approved billing into a draft sales invoice', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Billing with the invoice reference')])]
    public function invoice(string $id, DemurrageBillingService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $billing = $service->invoice($id);
        $this->named([$billing]);

        return $this->successResponse(new BillingResource($billing), $this->message('billing_invoiced'));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function counterparty(array $data): ?CounterpartyType
    {
        return isset($data['counterparty_type']) ? CounterpartyType::from((string) $data['counterparty_type']) : null;
    }

    /**
     * @param  list<array<string, mixed>>  $groups
     * @return array<string, float>
     */
    private function totals(array $groups): array
    {
        $totals = [];

        foreach ($groups as $group) {
            $totals[$group['currency']] = round(($totals[$group['currency']] ?? 0.0) + $group['total'], 2);
        }

        return $totals;
    }
}
