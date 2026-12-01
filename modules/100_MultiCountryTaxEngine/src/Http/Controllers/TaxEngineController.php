<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Modules\MultiCountryTaxEngine\Http\Requests\ResolveTaxRequest;
use Modules\MultiCountryTaxEngine\Http\Requests\StoreTaxRateVersionRequest;
use Modules\MultiCountryTaxEngine\Http\Requests\StoreTaxRuleMatrixRequest;
use Modules\MultiCountryTaxEngine\Http\Requests\ValidateVatRequest;
use Modules\MultiCountryTaxEngine\Models\TaxJurisdiction;
use Modules\MultiCountryTaxEngine\Models\TaxRateVersion;
use Modules\MultiCountryTaxEngine\Models\TaxRuleMatrix;
use Modules\MultiCountryTaxEngine\Models\VidaDrrSubmission;
use Modules\MultiCountryTaxEngine\Services\PeppolEn16931GeneratorService;
use Modules\MultiCountryTaxEngine\Services\TaxEngineResolverService;
use Modules\MultiCountryTaxEngine\Services\VidaDrrService;
use Modules\MultiCountryTaxEngine\Services\ViesUidValidationService;

final class TaxEngineController extends Controller
{
    public function __construct(
        private readonly TaxEngineResolverService $resolverService,
        private readonly ViesUidValidationService $viesUidService,
        private readonly PeppolEn16931GeneratorService $peppolGenerator,
        private readonly VidaDrrService $vidaDrrService,
    ) {}

    public function jurisdictions(): JsonResponse
    {
        $items = TaxJurisdiction::query()
            ->with(['rateVersions' => fn ($q) => $q->where('is_active', true)->orderBy('valid_from', 'desc')])
            ->where('is_active', true)
            ->orderBy('country_code')
            ->get();

        return response()->json([
            'success' => true,
            'message' => 'Tax jurisdictions retrieved',
            'data' => $items,
            'meta' => ['count' => $items->count()],
        ]);
    }

    public function storeRateVersion(StoreTaxRateVersionRequest $request): JsonResponse
    {
        $data = $request->validated();
        $data['tenant_id'] = $request->user()?->tenant_id ?? null;
        $data['is_active'] = true;

        $rate = TaxRateVersion::create($data);

        return response()->json([
            'success' => true,
            'message' => 'Tax rate version created',
            'data' => $rate,
            'meta' => [],
        ], 201);
    }

    public function rulesMatrix(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id ?? null;

        $rules = TaxRuleMatrix::query()
            ->where(function ($q) use ($tenantId): void {
                $q->whereNull('tenant_id');
                if ($tenantId !== null) {
                    $q->orWhere('tenant_id', $tenantId);
                }
            })
            ->where('is_active', true)
            ->orderBy('priority')
            ->get();

        return response()->json([
            'success' => true,
            'message' => 'Tax rule matrix retrieved',
            'data' => $rules,
            'meta' => ['count' => $rules->count()],
        ]);
    }

    public function storeRuleMatrix(StoreTaxRuleMatrixRequest $request): JsonResponse
    {
        $data = $request->validated();
        $data['tenant_id'] = $request->user()?->tenant_id ?? null;
        $data['is_active'] = true;

        $rule = TaxRuleMatrix::create($data);

        return response()->json([
            'success' => true,
            'message' => 'Tax rule created',
            'data' => $rule,
            'meta' => [],
        ], 201);
    }

    public function resolve(ResolveTaxRequest $request): JsonResponse
    {
        $input = $request->validated();
        $input['tenant_id'] = $request->user()?->tenant_id ?? null;

        $resolution = $this->resolverService->resolve($input);

        return response()->json([
            'success' => true,
            'message' => 'Tax regime resolved',
            'data' => $resolution,
            'meta' => [],
        ]);
    }

    public function validateVat(ValidateVatRequest $request): JsonResponse
    {
        $data = $request->validated();
        $result = $this->viesUidService->validate(
            $data['country_code'],
            $data['vat_number'],
            $request->user()?->tenant_id ?? null,
        );

        return response()->json([
            'success' => true,
            'message' => 'VAT/UID validation completed',
            'data' => $result,
            'meta' => [],
        ]);
    }

    public function generatePeppolXml(ResolveTaxRequest $request): JsonResponse
    {
        $input = $request->validated();
        $input['tenant_id'] = $request->user()?->tenant_id ?? null;
        $resolution = $this->resolverService->resolve($input);
        $peppol = $this->peppolGenerator->generate($request->all(), $resolution);

        return response()->json([
            'success' => true,
            'message' => 'Peppol BIS 3.0 XML generated',
            'data' => $peppol,
            'meta' => [],
        ]);
    }

    public function submitVidaDrr(ResolveTaxRequest $request): JsonResponse
    {
        $input = $request->validated();
        $input['tenant_id'] = $request->user()?->tenant_id ?? '00000000-0000-0000-0000-000000000000';
        $input['invoice_number'] = (string) $request->input('invoice_number', 'INV-' . time());

        $resolution = $this->resolverService->resolve($input);
        $peppol = $this->peppolGenerator->generate($input, $resolution);
        $submission = $this->vidaDrrService->createSubmission($input, $resolution, $peppol['sha256_hash']);

        return response()->json([
            'success' => true,
            'message' => 'ViDA DRR submission recorded',
            'data' => $submission,
            'meta' => [],
        ], 201);
    }

    public function periodicSummary(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id ?? null;

        $query = VidaDrrSubmission::query();
        if ($tenantId !== null) {
            $query->where('tenant_id', $tenantId);
        }

        $submissions = $query->orderByDesc('supply_date')->get();

        $ossBreakdown = $submissions
            ->where('regime', 'OSS')
            ->groupBy('buyer_country')
            ->map(fn ($rows, $country) => [
                'country_code' => $country,
                'taxable_amount' => round((float) $rows->sum('taxable_amount'), 2),
                'tax_amount' => round((float) $rows->sum('tax_amount'), 2),
                'transaction_count' => $rows->count(),
            ])
            ->values();

        return response()->json([
            'success' => true,
            'message' => 'Periodic tax & ViDA DRR summary retrieved',
            'data' => [
                'oss_country_breakdown' => $ossBreakdown,
                'vida_drr_submissions' => $submissions,
                'totals' => [
                    'taxable_amount' => round((float) $submissions->sum('taxable_amount'), 2),
                    'tax_amount' => round((float) $submissions->sum('tax_amount'), 2),
                    'submission_count' => $submissions->count(),
                ],
            ],
            'meta' => [],
        ]);
    }
}
