<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;
use Modules\BillsPortfolio\Application\Services\BillPrinter;
use Modules\BillsPortfolio\Application\Services\EffectLifecycle;
use Modules\BillsPortfolio\Application\Services\EffectRegistry;
use Modules\BillsPortfolio\Application\Services\StampRuleService;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Http\Controllers\Concerns\InteractsWithPortfolio;
use Modules\BillsPortfolio\Http\Requests\EndorseEffectRequest;
use Modules\BillsPortfolio\Http\Requests\RegisterEffectRequest;
use Modules\BillsPortfolio\Http\Requests\RenewEffectRequest;
use Modules\BillsPortfolio\Http\Requests\SettleEffectRequest;
use Modules\BillsPortfolio\Http\Requests\StampCalculationRequest;
use Modules\BillsPortfolio\Http\Requests\UpdateEffectRequest;
use Modules\BillsPortfolio\Http\Requests\UploadScanRequest;
use Modules\BillsPortfolio\Http\Resources\AttachmentResource;
use Modules\BillsPortfolio\Http\Resources\EffectResource;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * The vault of the instruments: registration against the open invoices, the scans, the printable form, the stamp duty calculator, the endorsement to a
 * supplier, the collection and the renewal.
 */
final class EffectController extends Controller
{
    use ApiResponse;
    use InteractsWithPortfolio;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bills-portfolio/effects', operationId: 'billsPortfolioEffectsIndex', summary: 'Effects of the portfolio (filter by status, type, direction, customer, due dates, stamp status)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Effects')])]
    public function index(Request $request, EffectRegistry $registry): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);

        return $this->paged($registry->paginate($request->query(), $this->perPage()), EffectResource::class);
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects', operationId: 'billsPortfolioEffectsStore', summary: 'Register a cheque, pagherò, accepted draft or payable bill', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Effect')])]
    public function store(RegisterEffectRequest $request, EffectRegistry $registry): JsonResponse
    {
        Gate::authorize('create', PortfolioEffect::class);

        return $this->successResponse(new EffectResource($registry->register($request->validated(), $this->userId())), $this->message('effect_registered'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/effects/{id}', operationId: 'billsPortfolioEffectsShow', summary: 'Effect with allocations, scans, audit trail and cases', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Effect')])]
    public function show(string $id, EffectRegistry $registry): JsonResponse
    {
        $effect = $registry->find($id);
        Gate::authorize('view', $effect);

        return $this->successResponse(new EffectResource($effect), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/bills-portfolio/effects/{id}', operationId: 'billsPortfolioEffectsUpdate', summary: 'Change the details of an effect still in the vault', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Effect')])]
    public function update(string $id, UpdateEffectRequest $request, EffectRegistry $registry): JsonResponse
    {
        Gate::authorize('update', $registry->find($id));

        return $this->successResponse(new EffectResource($registry->update($id, $request->validated(), $this->userId())), $this->message('effect_saved'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/scans', operationId: 'billsPortfolioEffectsScan', summary: 'Upload the front or back scan of the instrument', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Scan')])]
    public function scan(string $id, UploadScanRequest $request, EffectRegistry $registry): JsonResponse
    {
        Gate::authorize('update', $registry->find($id));

        return $this->successResponse(new AttachmentResource($registry->attach($id, (string) $request->validated('side'), $request->file('scan'), $this->userId())), $this->message('scan_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/effects/{id}/scans/{scanId}', operationId: 'billsPortfolioEffectsScanDownload', summary: 'Download (preview) a scan of the instrument', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Scan file')])]
    public function scanDownload(string $id, string $scanId, EffectRegistry $registry): StreamedResponse
    {
        Gate::authorize('view', $registry->find($id));
        $scan = $registry->attachment($id, $scanId);

        return Storage::disk('local')->response($scan->storage_path, $scan->original_name, ['Content-Type' => $scan->mime_type]);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/effects/{id}/form', operationId: 'billsPortfolioEffectsForm', summary: 'Printable promissory note or draft form (Modulo Cambiale), PDF', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function form(string $id, Request $request, EffectRegistry $registry, BillPrinter $printer): Response
    {
        $effect = $registry->find($id);
        Gate::authorize('view', $effect);

        return response($printer->bill($id, $request->query('language') === null ? null : (string) $request->query('language')), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="effect-'.$effect->protocol_number.'.pdf"']);
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/stamp-duty/calculate', operationId: 'billsPortfolioStampDutyCalculate', summary: 'Statutory stamp duty of a bill and compliance of the declared duty', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Stamp duty')])]
    public function stampDuty(StampCalculationRequest $request, StampRuleService $stamps): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);
        $data = $request->validated();

        return $this->successResponse($stamps->assess(EffectType::from((string) $data['effect_type']), (string) $data['amount'], isset($data['stamp_duty_declared']) ? (string) $data['stamp_duty_declared'] : null, (string) ($data['issue_date'] ?? now()->toDateString()), isset($data['country']) ? strtoupper((string) $data['country']) : null), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/endorse', operationId: 'billsPortfolioEffectsEndorse', summary: 'Endorse a receivable effect to a supplier (girata)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Effect')])]
    public function endorse(string $id, EndorseEffectRequest $request, EffectRegistry $registry, EffectLifecycle $lifecycle): JsonResponse
    {
        Gate::authorize('update', $registry->find($id));

        return $this->successResponse(new EffectResource($lifecycle->endorse($id, $request->validated(), $this->userId())), $this->message('effect_endorsed'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/settle', operationId: 'billsPortfolioEffectsSettle', summary: 'Collect a receivable effect or pay a payable bill', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Effect')])]
    public function settle(string $id, SettleEffectRequest $request, EffectRegistry $registry, EffectLifecycle $lifecycle): JsonResponse
    {
        Gate::authorize('update', $registry->find($id));

        return $this->successResponse(new EffectResource($lifecycle->settle($id, $request->validated(), $this->userId())), $this->message('effect_settled'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/renewal-preview', operationId: 'billsPortfolioEffectsRenewalPreview', summary: 'Figures of a renewal: interest, payment on account and the new bill', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Renewal figures')])]
    public function renewalPreview(string $id, RenewEffectRequest $request, EffectRegistry $registry, EffectLifecycle $lifecycle): JsonResponse
    {
        $effect = $registry->find($id);
        Gate::authorize('view', $effect);

        return $this->successResponse($lifecycle->figures($effect, $request->validated()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/renew', operationId: 'billsPortfolioEffectsRenew', summary: 'Total or partial renewal of an effect (new bill for the residual plus deferral interest)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Original and renewal effects')])]
    public function renew(string $id, RenewEffectRequest $request, EffectRegistry $registry, EffectLifecycle $lifecycle): JsonResponse
    {
        Gate::authorize('update', $registry->find($id));
        $result = $lifecycle->renew($id, $request->validated(), $this->userId());

        return $this->successResponse(['original' => new EffectResource($result['original']), 'renewal' => new EffectResource($result['renewal'])], $this->message('effect_renewed'), Response::HTTP_CREATED);
    }
}
