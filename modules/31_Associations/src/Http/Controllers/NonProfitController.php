<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Associations\Http\Requests\ApplyNonProfitDefaultsRequest;
use Modules\Associations\Http\Requests\MemberHouseholdRequest;
use Modules\Associations\Http\Resources\AssociationRecordResource;
use Modules\Associations\Models\Member;
use Modules\Associations\OpenApi\AssociationGet;
use Modules\Associations\OpenApi\AssociationPost;
use Modules\Associations\OpenApi\AssociationPut;
use Modules\Associations\Services\NonProfitDefaultsService;
use Modules\Associations\Services\NonProfitQueries;
use Modules\Associations\Support\AssociationCapability;

/**
 * The overview of the non-profit area: the dashboard of the year, the member directory with the dues, and the household and voting right of a member.
 */
final class NonProfitController extends AssociationController
{
    public function __construct(private readonly NonProfitQueries $queries, private readonly NonProfitDefaultsService $defaults) {}

    #[AssociationGet('/api/v1/associations/nonprofit/dashboard', 'showAssociationNonProfitDashboard', 'Members, dues, funds and deductible donations of a year', query: ['year'], response: 'AssociationNonProfitDashboard')]
    public function dashboard(Request $request): JsonResponse
    {
        $this->allow(AssociationCapability::Read);

        return response()->json(['data' => $this->queries->dashboard($request->integer('year', (int) now()->year))]);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/member-directory', 'listAssociationMemberDirectory', 'Member register with category, household, voting right and state of the dues', query: ['search', 'status', 'membership_type_id', 'family_id', 'voting_rights', 'dues', 'per_page'], response: 'AssociationRecord')]
    public function directory(Request $request): JsonResponse
    {
        $this->allow(AssociationCapability::Read);
        $page = $this->queries->memberDirectory([
            'search' => $request->query('search'),
            'status' => $request->query('status'),
            'membership_type_id' => $request->query('membership_type_id'),
            'family_id' => $request->query('family_id'),
            'voting_rights' => $request->has('voting_rights') ? $request->boolean('voting_rights') : null,
            'dues' => $request->query('dues'),
        ], $this->perPage($request));

        return response()->json(['data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]]);
    }

    #[AssociationPut('/api/v1/associations/nonprofit/members/{id}/household', 'updateAssociationMemberHousehold', 'Link a member to a household, mark the head and set the voting right', 'AssociationMemberHouseholdRequest', response: 'AssociationRecord')]
    public function household(MemberHouseholdRequest $request, string $id): AssociationRecordResource
    {
        $this->allow(AssociationCapability::Manage);
        $member = Member::query()->findOrFail($id);
        $member->update($request->validated());

        return new AssociationRecordResource($member->refresh());
    }

    #[AssociationPost('/api/v1/associations/nonprofit/defaults', 'applyAssociationNonProfitDefaults', 'Create the default membership categories, their annual fee plans, the family discount and the fund templates; what exists is kept', 'AssociationNonProfitDefaultsRequest', response: 'AssociationNonProfitDefaults')]
    public function applyDefaults(ApplyNonProfitDefaultsRequest $request): JsonResponse
    {
        $this->allow(AssociationCapability::Manage);

        return response()->json(['data' => $this->defaults->apply($request->validated())], 201);
    }
}
