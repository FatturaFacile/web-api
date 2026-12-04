<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BillsPortfolio\Application\Services\AccountDefaultService;
use Modules\BillsPortfolio\Application\Services\CastellettoService;
use Modules\BillsPortfolio\Application\Services\StampRuleService;
use Modules\BillsPortfolio\Http\Controllers\Concerns\InteractsWithPortfolio;
use Modules\BillsPortfolio\Http\Requests\AccountDefaultRequest;
use Modules\BillsPortfolio\Http\Requests\CeilingRequest;
use Modules\BillsPortfolio\Http\Requests\StampRuleRequest;
use Modules\BillsPortfolio\Http\Resources\StampRuleResource;
use Modules\BillsPortfolio\Models\AccountDefault;
use Modules\BillsPortfolio\Models\StampRule;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Configuration of the portfolio: the stamp duty rules, the castelletto ceiling of the bank accounts and the ledger accounts of the posting roles.
 */
final class SettingsController extends Controller
{
    use ApiResponse;
    use InteractsWithPortfolio;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bills-portfolio/stamp-rules', operationId: 'billsPortfolioStampRulesIndex', summary: 'Stamp duty rules (global defaults and company rules)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function stampRules(StampRuleService $service): JsonResponse
    {
        Gate::authorize('viewAny', StampRule::class);

        return $this->successResponse(StampRuleResource::collection($service->all()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/stamp-rules', operationId: 'billsPortfolioStampRulesStore', summary: 'Create a stamp duty rule of the company', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function storeStampRule(StampRuleRequest $request, StampRuleService $service): JsonResponse
    {
        Gate::authorize('create', StampRule::class);

        return $this->successResponse(new StampRuleResource($service->create($request->validated(), $this->userId())), $this->message('stamp_rule_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/bills-portfolio/stamp-rules/{id}', operationId: 'billsPortfolioStampRulesUpdate', summary: 'Change a stamp duty rule of the company', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function updateStampRule(string $id, StampRuleRequest $request, StampRuleService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new StampRuleResource($service->update($id, $request->validated(), $this->userId())), $this->message('stamp_rule_saved'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/castelletto', operationId: 'billsPortfolioCastelletto', summary: 'Castelletto for discount and SBF per bank account: ceiling, used, available', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Castelletto')])]
    public function castelletto(CastellettoService $service): JsonResponse
    {
        Gate::authorize('viewAny', StampRule::class);

        return $this->successResponse($service->dashboard(), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/bills-portfolio/castelletto/{bankAccountId}', operationId: 'billsPortfolioCastellettoCeiling', summary: 'Set the castelletto ceiling for discount and SBF of a bank account', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Castelletto')])]
    public function setCeiling(string $bankAccountId, CeilingRequest $request, CastellettoService $service): JsonResponse
    {
        Gate::authorize('create', StampRule::class);

        return $this->successResponse($service->setCeiling($bankAccountId, (string) $request->validated('fido_castelletto_sbf_sconto')), $this->message('ceiling_saved'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/account-defaults', operationId: 'billsPortfolioAccountDefaultsIndex', summary: 'Ledger accounts of the portfolio posting roles', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Account defaults')])]
    public function accountDefaults(AccountDefaultService $service): JsonResponse
    {
        Gate::authorize('viewAny', AccountDefault::class);

        return $this->successResponse($service->all(), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/bills-portfolio/account-defaults/{role}', operationId: 'billsPortfolioAccountDefaultsSave', summary: 'Point a posting role to another ledger account of the company', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Account default')])]
    public function saveAccountDefault(string $role, AccountDefaultRequest $request, AccountDefaultService $service): JsonResponse
    {
        Gate::authorize('create', AccountDefault::class);

        return $this->successResponse($service->save($role, $request->validated(), $this->userId()), $this->message('account_default_saved'));
    }
}
