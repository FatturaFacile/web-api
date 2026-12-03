<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Associations\Http\Requests\FundMovementRequest;
use Modules\Associations\Http\Requests\SaveFundProjectRequest;
use Modules\Associations\Http\Resources\AssociationRecordResource;
use Modules\Associations\Models\FundMovement;
use Modules\Associations\Models\FundProject;
use Modules\Associations\OpenApi\AssociationGet;
use Modules\Associations\OpenApi\AssociationPost;
use Modules\Associations\OpenApi\AssociationPut;
use Modules\Associations\Services\FundAccountingService;
use Modules\Associations\Support\AssociationCapability;

/**
 * The funds of the association (fondi vincolati / zweckgebundene Fonds): their register, the releases and the balance of each against the unrestricted fund.
 */
final class FundProjectController extends AssociationController
{
    public function __construct(private readonly FundAccountingService $funds) {}

    #[AssociationGet('/api/v1/associations/nonprofit/funds', 'listAssociationFunds', 'The restricted fund projects', query: ['per_page'], response: 'AssociationRecord')]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->allow(AssociationCapability::Read);

        return AssociationRecordResource::collection(FundProject::query()->orderBy('code')->gridPaginate($this->perPage($request)));
    }

    #[AssociationPost('/api/v1/associations/nonprofit/funds', 'createAssociationFund', 'Open a restricted fund project', 'AssociationFundProjectRequest', response: 'AssociationRecord')]
    public function store(SaveFundProjectRequest $request): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);

        return (new AssociationRecordResource($this->funds->createFund($request->validated())))->response()->setStatusCode(201);
    }

    #[AssociationPut('/api/v1/associations/nonprofit/funds/{id}', 'updateAssociationFund', 'Change a restricted fund project', 'AssociationFundProjectRequest', response: 'AssociationRecord')]
    public function update(SaveFundProjectRequest $request, string $id): AssociationRecordResource
    {
        $this->allow(AssociationCapability::Finance);
        $fund = FundProject::query()->findOrFail($id);
        $fund->update($request->validated());

        return new AssociationRecordResource($fund->refresh());
    }

    #[AssociationGet('/api/v1/associations/nonprofit/fund-balances', 'listAssociationFundBalances', 'Income, releases and balance of every fund against the unrestricted fund', query: ['year'], response: 'AssociationFundBalances')]
    public function balances(Request $request): JsonResponse
    {
        $this->allow(AssociationCapability::Read);

        return response()->json(['data' => $this->funds->balances($request->filled('year') ? $request->integer('year') : null)]);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/funds/{id}/movements', 'listAssociationFundMovements', 'Allocations and releases of a fund', query: ['per_page'], response: 'AssociationRecord')]
    public function movements(Request $request, string $id): AnonymousResourceCollection
    {
        $this->allow(AssociationCapability::Read);

        return AssociationRecordResource::collection(FundMovement::query()->where('fund_project_id', FundProject::query()->findOrFail($id)->id)->orderByDesc('moved_on')->gridPaginate($this->perPage($request)));
    }

    #[AssociationPost('/api/v1/associations/nonprofit/funds/{id}/movements', 'recordAssociationFundMovement', 'Allocate to or release from a fund; a release never takes the balance below zero', 'AssociationFundMovementRequest', response: 'AssociationRecord')]
    public function recordMovement(FundMovementRequest $request, string $id): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);
        $movement = $this->funds->recordMovement(FundProject::query()->findOrFail($id), $request->validated());

        return (new AssociationRecordResource($movement))->response()->setStatusCode(201);
    }
}
