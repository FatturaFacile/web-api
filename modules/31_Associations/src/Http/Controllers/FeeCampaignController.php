<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Associations\Http\Requests\PreviewFeeCampaignRequest;
use Modules\Associations\Http\Requests\StoreFeeCampaignRequest;
use Modules\Associations\Http\Resources\AssociationRecordResource;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\OpenApi\AssociationGet;
use Modules\Associations\OpenApi\AssociationPost;
use Modules\Associations\Services\FeeCampaignService;
use Modules\Associations\Services\FeeNoticeService;
use Modules\Associations\Services\NonProfitQueries;
use Modules\Associations\Support\AssociationCapability;

/**
 * The yearly membership fee campaign: preview of what every member is charged, the run of the batch with its progress, and the payment notices (Swiss QR-bill
 * with the optional open-amount donation slip, or the letter of the Italian channels) as one download.
 */
final class FeeCampaignController extends AssociationController
{
    public function __construct(
        private readonly FeeCampaignService $campaigns,
        private readonly FeeNoticeService $notices,
        private readonly NonProfitQueries $queries,
    ) {}

    #[AssociationGet('/api/v1/associations/nonprofit/fee-campaigns', 'listAssociationFeeCampaigns', 'Annual fee campaigns', query: ['fiscal_year', 'per_page'], response: 'AssociationRecord')]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->allow(AssociationCapability::Read);

        return AssociationRecordResource::collection(FeeCampaign::query()
            ->when($request->filled('fiscal_year'), static fn ($query) => $query->where('fiscal_year', $request->integer('fiscal_year')))
            ->orderByDesc('fiscal_year')->orderByDesc('created_at')
            ->gridPaginate($this->perPage($request)));
    }

    #[AssociationPost('/api/v1/associations/nonprofit/fee-campaigns/preview', 'previewAssociationFeeCampaign', 'What every member would be charged: plan price, household discount, honorary and fee-free members waived', 'AssociationFeeCampaignPreviewRequest', response: 'AssociationFeeCampaignPreview')]
    public function preview(PreviewFeeCampaignRequest $request): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);
        $rows = $this->campaigns->preview($request->validated());

        return response()->json(['data' => $rows, 'meta' => [
            'members' => count($rows),
            'total' => array_reduce($rows, static fn (string $total, array $row): string => bcadd($total, (string) $row['final_amount'], 2), '0.00'),
        ]]);
    }

    #[AssociationPost('/api/v1/associations/nonprofit/fee-campaigns', 'createAssociationFeeCampaign', 'Prepare a fee campaign for the year', 'AssociationFeeCampaignRequest', response: 'AssociationRecord')]
    public function store(StoreFeeCampaignRequest $request): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);

        return (new AssociationRecordResource($this->campaigns->create($request->validated())))->response()->setStatusCode(201);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/fee-campaigns/{id}', 'showAssociationFeeCampaign', 'Progress, totals and collection rate of a fee campaign', response: 'AssociationFeeCampaignSummary')]
    public function show(string $id): JsonResponse
    {
        $this->allow(AssociationCapability::Read);

        return response()->json(['data' => $this->campaigns->summary(FeeCampaign::query()->findOrFail($id))]);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/fee-campaigns/{id}/items', 'listAssociationFeeCampaignItems', 'The fee of every member in a campaign with its state', response: 'AssociationRecord')]
    public function items(string $id): JsonResponse
    {
        $this->allow(AssociationCapability::Read);

        return response()->json(['data' => $this->queries->campaignItems(FeeCampaign::query()->findOrFail($id))]);
    }

    #[AssociationPost('/api/v1/associations/nonprofit/fee-campaigns/{id}/start', 'startAssociationFeeCampaign', 'Run the batch: charge every member, here for a small register or on the queue for a large one', response: 'AssociationRecord')]
    public function start(string $id): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);
        $campaign = $this->campaigns->start(FeeCampaign::query()->findOrFail($id));

        return (new AssociationRecordResource($campaign))->response()->setStatusCode($campaign->status->value === 'processing' ? 202 : 200);
    }

    #[AssociationPost('/api/v1/associations/nonprofit/fee-campaigns/{id}/retry', 'retryAssociationFeeCampaign', 'Charge again the members whose fee failed', response: 'AssociationRecord')]
    public function retry(string $id): AssociationRecordResource
    {
        $this->allow(AssociationCapability::Finance);

        return new AssociationRecordResource($this->campaigns->process(FeeCampaign::query()->findOrFail($id)));
    }

    #[AssociationGet('/api/v1/associations/nonprofit/fee-campaigns/{id}/notices', 'downloadAssociationFeeNotices', 'All the payment notices of a campaign as one PDF (QR-bill or letters)', file: true)]
    public function notices(string $id): Response
    {
        $this->allow(AssociationCapability::Finance);
        $campaign = FeeCampaign::query()->findOrFail($id);

        return $this->pdf($this->notices->pdf($campaign), "fee-notices-{$campaign->fiscal_year}.pdf");
    }

    #[AssociationGet('/api/v1/associations/nonprofit/fee-campaigns/{id}/items/{item}/notice', 'downloadAssociationFeeNotice', 'The payment notice of one member', file: true)]
    public function notice(string $id, string $item): Response
    {
        $this->allow(AssociationCapability::Finance);
        $campaign = FeeCampaign::query()->findOrFail($id);

        return $this->pdf($this->notices->pdf($campaign, [$item]), "fee-notice-{$item}.pdf");
    }

    #[AssociationGet('/api/v1/associations/nonprofit/donation-slip', 'downloadAssociationDonationSlip', 'A Swiss QR-bill without an amount for a voluntary donation', query: ['message'], file: true)]
    public function donationSlip(Request $request): Response
    {
        $this->allow(AssociationCapability::Finance);

        return $this->pdf($this->notices->openAmountSlip(mb_substr((string) $request->query('message', (string) __('association_nonprofit.donation_slip_default')), 0, 140)), 'donation-slip.pdf');
    }
}
