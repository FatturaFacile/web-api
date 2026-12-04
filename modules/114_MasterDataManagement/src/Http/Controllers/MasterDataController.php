<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MasterDataManagement\Application\Commands\MergeDuplicateBusinessPartnersCommand;
use Modules\MasterDataManagement\Application\Commands\ResolveDuplicateCandidateCommand;
use Modules\MasterDataManagement\Application\Handlers\DetectDuplicatePartnerBeforeSaveHandler;
use Modules\MasterDataManagement\Application\Handlers\LookupCompanyInOfficialRegistriesHandler;
use Modules\MasterDataManagement\Application\Handlers\MergeDuplicateBusinessPartnersHandler;
use Modules\MasterDataManagement\Application\Handlers\ResolveDuplicateCandidateHandler;
use Modules\MasterDataManagement\Application\Queries\DetectDuplicatePartnerBeforeSaveQuery;
use Modules\MasterDataManagement\Application\Queries\LookupCompanyInOfficialRegistriesQuery;
use Modules\MasterDataManagement\Application\Queries\MasterDataReadQueries;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Domain\Exceptions\MasterDataException;
use Modules\MasterDataManagement\Http\Requests\BatchEnrichRequest;
use Modules\MasterDataManagement\Http\Requests\DetectDuplicatesRequest;
use Modules\MasterDataManagement\Http\Requests\MergePartnersRequest;
use Modules\MasterDataManagement\Http\Requests\RegistryLookupRequest;
use Modules\MasterDataManagement\Http\Requests\ResolveCandidateRequest;
use Modules\MasterDataManagement\Http\Resources\DuplicateCandidateResource;
use Modules\MasterDataManagement\Http\Resources\MergeAuditResource;
use Modules\MasterDataManagement\Http\Resources\RegistryLookupResultResource;
use Modules\MasterDataManagement\Jobs\EnrichBusinessPartnersBatchJob;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;
use OpenApi\Attributes as OA;

/**
 * Master Data Management (Mod 145): official registry lookup (ZEFIX / UID-Register, Registro Imprese / VIES / INI-PEC), duplicate detection before save, atomic
 * partner merge, the deduplication review queue, the batch enrichment and the merge audit log. Thin: every rule lives in the handlers.
 */
final class MasterDataController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/mdm/registry-lookup', operationId: 'mdmRegistryLookup', summary: 'Search the official registries by UID, VAT number, tax code or company name', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Ranked registry results and the registries that could not be reached')])]
    public function registryLookup(RegistryLookupRequest $request, LookupCompanyInOfficialRegistriesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', MasterDataDeduplicationCandidate::class);

        $outcome = $handler->handle(new LookupCompanyInOfficialRegistriesQuery(
            (string) $request->validated('q'),
            RegistryScope::tryFrom((string) $request->validated('scope', 'auto')) ?? RegistryScope::Auto,
            $request->validated('country'),
            $request->validated('canton'),
            (int) $request->validated('limit', 10),
        ));

        return $this->successResponse(
            RegistryLookupResultResource::collection($outcome->results)->resolve(),
            __('mdm.messages.lookup_done'),
            200,
            ['query_type' => $outcome->queryType->value, 'normalized_term' => $outcome->normalizedTerm, 'from_cache' => $outcome->fromCache, 'warnings' => $outcome->warnings],
        );
    }

    #[OA\Post(path: '/api/v1/mdm/detect-duplicates', operationId: 'mdmDetectDuplicates', summary: 'Detect the stored partners a partner about to be saved would duplicate', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Matches with score and reasons')])]
    public function detectDuplicates(DetectDuplicatesRequest $request, DetectDuplicatePartnerBeforeSaveHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', MasterDataDeduplicationCandidate::class);

        $matches = $handler->handle(new DetectDuplicatePartnerBeforeSaveQuery(
            $this->tenantId(),
            $request->payload(),
            $request->validated('exclude_partner_id'),
            (bool) $request->validated('persist', false),
        ));

        return $this->successResponse($matches, __('mdm.messages.duplicates_checked'), 200, ['count' => count($matches)]);
    }

    #[OA\Get(path: '/api/v1/mdm/merge-preview', operationId: 'mdmMergePreview', summary: 'Partners side by side with the documents a merge would move', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Merge wizard data')])]
    public function mergePreview(MergePartnersRequest $request, MasterDataReadQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', MasterDataDeduplicationCandidate::class);

        return $this->handled(fn (): JsonResponse => $this->successResponse($queries->mergePreview($this->tenantId(), array_values($request->validated('partner_ids'))), __('mdm.messages.preview_loaded')));
    }

    #[OA\Post(path: '/api/v1/mdm/merge', operationId: 'mdmMerge', summary: 'Merge duplicate partners into a survivor in one atomic transaction', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Audit records of the merge')])]
    public function merge(MergePartnersRequest $request, MergeDuplicateBusinessPartnersHandler $handler, MasterDataReadQueries $queries): JsonResponse
    {
        Gate::authorize('create', PartnerMergeAuditRecord::class);

        return $this->handled(function () use ($request, $handler, $queries): JsonResponse {
            $records = $handler->handle(new MergeDuplicateBusinessPartnersCommand(
                $this->tenantId(),
                (string) $request->validated('survivor_partner_id'),
                array_values($request->validated('absorbed_partner_ids')),
                (array) $request->validated('field_resolutions', []),
                $this->userId(),
            ));

            $partners = $queries->partnerSummaries($this->tenantId(), collect($records)->flatMap(fn (PartnerMergeAuditRecord $r): array => [$r->survivor_partner_id, $r->absorbed_partner_id])->all());

            return $this->successResponse(
                array_map(static fn (PartnerMergeAuditRecord $record): MergeAuditResource => (new MergeAuditResource($record))->withPartners($partners), $records),
                __('mdm.messages.merged'),
            );
        });
    }

    #[OA\Get(path: '/api/v1/mdm/duplicates', operationId: 'mdmDuplicatesIndex', summary: 'Deduplication review queue (filter resolution_action, source, min_score, partner_id)', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Candidates')])]
    public function duplicates(MasterDataReadQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', MasterDataDeduplicationCandidate::class);

        $page = $queries->candidates($this->tenantId(), request()->query(), $this->perPage());
        $items = collect($page->items());
        $partners = $queries->partnerSummaries($this->tenantId(), $items->flatMap(fn (MasterDataDeduplicationCandidate $c): array => [$c->existing_partner_id, $c->other_partner_id])->all());

        return $this->successResponse(
            $items->map(fn (MasterDataDeduplicationCandidate $candidate): DuplicateCandidateResource => (new DuplicateCandidateResource($candidate))->withPartners($partners))->all(),
            __('mdm.messages.listed'),
            200,
            ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()],
        );
    }

    #[OA\Post(path: '/api/v1/mdm/duplicates/{id}/resolve', operationId: 'mdmDuplicatesResolve', summary: 'Resolve a deduplication candidate: Merge, KeepBoth or Discard', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Resolved candidate')])]
    public function resolve(ResolveCandidateRequest $request, string $id, ResolveDuplicateCandidateHandler $handler, MasterDataReadQueries $queries): JsonResponse
    {
        Gate::authorize('create', MasterDataDeduplicationCandidate::class);

        return $this->handled(function () use ($request, $id, $handler, $queries): JsonResponse {
            $candidate = $handler->handle(new ResolveDuplicateCandidateCommand(
                $this->tenantId(),
                $id,
                ResolutionAction::from((string) $request->validated('action')),
                $this->userId(),
                $request->validated('survivor_partner_id'),
                (array) $request->validated('field_resolutions', []),
            ));

            $partners = $queries->partnerSummaries($this->tenantId(), [$candidate->existing_partner_id, $candidate->other_partner_id]);

            return $this->successResponse((new DuplicateCandidateResource($candidate))->withPartners($partners), __('mdm.messages.candidate_resolved'));
        });
    }

    #[OA\Post(path: '/api/v1/mdm/batch-enrich', operationId: 'mdmBatchEnrich', summary: 'Queue the enrichment and duplicate scan of all partners of the company', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 202, description: 'Batch queued')])]
    public function batchEnrich(BatchEnrichRequest $request): JsonResponse
    {
        Gate::authorize('create', MasterDataDeduplicationCandidate::class);

        $enrich = (bool) $request->validated('enrich', true);
        $scan = (bool) $request->validated('scan_duplicates', true);
        dispatch(new EnrichBusinessPartnersBatchJob($this->tenantId(), $enrich, $scan));

        return $this->successResponse(['enrich' => $enrich, 'scan_duplicates' => $scan], __('mdm.messages.batch_queued'), 202);
    }

    #[OA\Get(path: '/api/v1/mdm/merge-audits', operationId: 'mdmMergeAudits', summary: 'Audit log of the partner merges (filter survivor_partner_id, absorbed_partner_id)', security: self::SECURITY, tags: ['Master data'], responses: [new OA\Response(response: 200, description: 'Audit records')])]
    public function mergeAudits(MasterDataReadQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PartnerMergeAuditRecord::class);

        $page = $queries->mergeAudits($this->tenantId(), request()->query(), $this->perPage());
        $items = collect($page->items());
        $partners = $queries->partnerSummaries($this->tenantId(), $items->flatMap(fn (PartnerMergeAuditRecord $r): array => [$r->survivor_partner_id, $r->absorbed_partner_id])->all());

        return $this->successResponse(
            $items->map(fn (PartnerMergeAuditRecord $record): MergeAuditResource => (new MergeAuditResource($record))->withPartners($partners))->all(),
            __('mdm.messages.listed'),
            200,
            ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()],
        );
    }

    private function tenantId(): string
    {
        return (string) app(TenantContext::class)->getTenantId();
    }

    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(): int
    {
        return max(1, min(100, (int) request()->query('per_page', 25)));
    }

    /**
     * Runs the action and answers a violated master data rule as RFC 7807 problem details in the language of the user.
     *
     * @param  callable(): JsonResponse  $action
     */
    private function handled(callable $action): JsonResponse
    {
        try {
            return $action();
        } catch (MasterDataException $exception) {
            return $this->problemDetailsResponse(__('mdm.errors.title'), __('mdm.errors.'.$exception->errorKey, $exception->replace), $exception->status);
        }
    }
}
