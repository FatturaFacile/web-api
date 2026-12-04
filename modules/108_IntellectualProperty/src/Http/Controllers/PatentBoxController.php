<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Commands\GeneratePatentBoxDossierCommand;
use Modules\IntellectualProperty\Application\Handlers\ComputePatentBoxNexusAndSuperDeductionHandler;
use Modules\IntellectualProperty\Application\Handlers\GeneratePatentBoxDossierHandler;
use Modules\IntellectualProperty\Application\Queries\ComputePatentBoxNexusAndSuperDeductionQuery;
use Modules\IntellectualProperty\Application\Services\PatentBoxService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\DossierRequest;
use Modules\IntellectualProperty\Http\Requests\PatentBoxRequest;
use Modules\IntellectualProperty\Http\Resources\LedgerResource;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;
use OpenApi\Attributes as OA;

/**
 * Patent Box CH (Art. 24a-24b LAID) and IT (D.L. 146/2021, 110%) compliance cockpit: nexus ratio, relief / super deduction, recapture tracker and the
 * documentation dossier with the SHA-256 hash and time stamp.
 */
final class PatentBoxController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    private const array OVERRIDES = [
        'currency', 'qualifying_rd_internal_costs', 'qualifying_rd_unrelated_outsourced_costs', 'non_qualifying_related_party_rd_costs', 'ip_acquisition_costs',
        'eligible_ip_gross_income', 'eligible_ip_net_profit', 'ch_cantonal_relief_percentage',
    ];

    #[OA\Post(path: '/api/v1/ip/patent-box/compute', operationId: 'ipPatentBoxCompute', summary: 'Compute the nexus ratio and the Swiss relief / Italian super deduction (nothing is saved)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Computation')])]
    public function compute(PatentBoxRequest $request, ComputePatentBoxNexusAndSuperDeductionHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', IpPatentBoxLedger::class);

        return $this->successResponse($handler->handle(new ComputePatentBoxNexusAndSuperDeductionQuery(
            (string) $request->validated('ip_family_id'),
            (int) $request->validated('fiscal_year'),
            (string) $request->validated('tax_regime'),
            $request->safe()->only(self::OVERRIDES),
        )), $this->message('patent_box_computed'));
    }

    #[OA\Get(path: '/api/v1/ip/patent-box/ledgers', operationId: 'ipPatentBoxLedgersIndex', summary: 'Patent Box ledgers with filters (family, year, regime)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Ledgers')])]
    public function index(PatentBoxService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpPatentBoxLedger::class);

        return $this->successResponse(LedgerResource::collection($service->ledgers($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/patent-box/ledgers', operationId: 'ipPatentBoxLedgersStore', summary: 'Save the Patent Box ledger of a family, a year and a regime', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Ledger')])]
    public function store(PatentBoxRequest $request, PatentBoxService $service): JsonResponse
    {
        Gate::authorize('create', IpPatentBoxLedger::class);

        return $this->createdResponse(new LedgerResource($service->save(
            (string) $request->validated('ip_family_id'),
            (int) $request->validated('fiscal_year'),
            (string) $request->validated('tax_regime'),
            $request->safe()->only(self::OVERRIDES),
            $this->userId(),
        )), $this->message('ledger_saved'));
    }

    #[OA\Get(path: '/api/v1/ip/patent-box/ledgers/{id}', operationId: 'ipPatentBoxLedgersShow', summary: 'A Patent Box ledger with the dossier snapshot', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function show(string $id, PatentBoxService $service): JsonResponse
    {
        $ledger = $service->ledger($id);
        Gate::authorize('view', $ledger);

        return $this->successResponse(new LedgerResource($ledger->load('family:id,code,title')), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/patent-box/ledgers/{id}/dossier', operationId: 'ipPatentBoxLedgersDossier', summary: 'Generate the penalty protection dossier (optionally seal it with the time stamp)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function dossier(DossierRequest $request, string $id, PatentBoxService $service, GeneratePatentBoxDossierHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->ledger($id));

        return $this->successResponse(new LedgerResource($handler->handle(new GeneratePatentBoxDossierCommand($id, $request->boolean('seal')))), $this->message('dossier_generated'));
    }

    #[OA\Post(path: '/api/v1/ip/patent-box/ledgers/{id}/seal', operationId: 'ipPatentBoxLedgersSeal', summary: 'Seal the dossier: time-stamp its hash and archive it', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function seal(DossierRequest $request, string $id, PatentBoxService $service): JsonResponse
    {
        Gate::authorize('update', $service->ledger($id));

        return $this->successResponse(new LedgerResource($service->seal($id)), $this->message('dossier_sealed'));
    }

    #[OA\Get(path: '/api/v1/ip/patent-box/ledgers/{id}/verify', operationId: 'ipPatentBoxLedgersVerify', summary: 'Verify the integrity hash of the dossier', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Verification')])]
    public function verify(string $id, PatentBoxService $service): JsonResponse
    {
        Gate::authorize('view', $service->ledger($id));

        return $this->successResponse($service->verify($id), $this->message('listed'));
    }
}
