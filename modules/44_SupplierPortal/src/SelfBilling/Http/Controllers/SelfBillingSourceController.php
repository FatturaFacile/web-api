<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Http\Requests\SourceListRequest;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingRunService;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;
use OpenApi\Attributes as OA;

/**
 * The records that can still be billed: approved goods receipts or certified work statements of a supplier (or of one
 * agreement) in a period, none of them already claimed by a run.
 */
final class SelfBillingSourceController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly SelfBillingRunService $runs) {}

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/sources', operationId: 'listSelfBillingSources', description: 'Unbilled sources per active agreement of a supplier (supplier_id) or of one agreement (agreement_id) between from and to. Each source states quantity, price, net amount and VAT rate; pass the chosen ids as source_ids when creating a run.', summary: 'List unbilled sources', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [
        new OA\Parameter(name: 'agreement_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'from', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'to', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'date')),
    ], responses: [
        new OA\Response(response: 200, description: 'Sources', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(SourceListRequest $request): JsonResponse
    {
        $this->authorize('viewAny', SelfBillingRun::class);
        $from = CarbonImmutable::parse((string) $request->validated('from'));
        $to = CarbonImmutable::parse((string) $request->validated('to'));

        $agreements = SelfBillingAgreement::query()
            ->where('tenant_id', $this->tenantId())
            ->where('status', AgreementStatus::Active->value)
            ->when($request->filled('agreement_id'), static fn ($query) => $query->where('id', (string) $request->validated('agreement_id')))
            ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->validated('supplier_id')))
            ->orderBy('agreement_number')
            ->get();

        return response()->json(['data' => $agreements->map(fn (SelfBillingAgreement $agreement): array => [
            'agreement_id' => (string) $agreement->id,
            'agreement_number' => $agreement->agreement_number,
            'supplier_id' => (string) $agreement->supplier_id,
            'source_type' => $agreement->source_type,
            'currency' => $agreement->currency,
            'items' => array_map(static fn (SourceItem $item): array => $item->toArray(), $this->runs->unbilled($agreement, $from, $to)),
        ])->values()]);
    }
}
