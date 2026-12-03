<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\InternationalTaxEngine\Application\Commands\DeleteVatRateIntervalCommand;
use Modules\InternationalTaxEngine\Application\Commands\DeleteVatRateIntervalHandler;
use Modules\InternationalTaxEngine\Application\Commands\SaveVatRateIntervalCommand;
use Modules\InternationalTaxEngine\Application\Commands\SaveVatRateIntervalHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetTimeVersionedVatRatesHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetTimeVersionedVatRatesQuery;
use Modules\InternationalTaxEngine\Http\Controllers\Concerns\InteractsWithTaxEngine;
use Modules\InternationalTaxEngine\Http\Requests\SaveVatRateIntervalRequest;
use Modules\InternationalTaxEngine\Http\Requests\VatRatesFilterRequest;
use Modules\InternationalTaxEngine\Models\VatCode;
use OpenApi\Attributes as OA;

/**
 * Time-versioned VAT / MWST codes of Switzerland and the EU-27 with their validity intervals.
 */
final class VatRateController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxEngine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-engine/vat-rates', operationId: 'taxEngineVatRates', summary: 'VAT codes with their rate history, by jurisdiction, category and date', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'VAT codes')])]
    public function index(VatRatesFilterRequest $request, GetTimeVersionedVatRatesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', VatCode::class);

        $query = new GetTimeVersionedVatRatesQuery(
            country: $request->query('country') === null ? null : (string) $request->query('country'),
            category: $request->query('category') === null ? null : (string) $request->query('category'),
            onDate: $request->query('on_date') === null ? null : (string) $request->query('on_date'),
            search: $request->query('search') === null ? null : (string) $request->query('search'),
            locale: $this->locale(),
        );

        return $this->successResponse($handler->handle($query), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/vat-rates/{id}/intervals', operationId: 'taxEngineVatRateIntervalCreate', summary: 'Add a validity interval to a VAT code (a global code is copied into the company first)', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 201, description: 'Interval saved')])]
    public function storeInterval(string $id, SaveVatRateIntervalRequest $request, SaveVatRateIntervalHandler $handler): JsonResponse
    {
        Gate::authorize('create', VatCode::class);

        $code = $handler->handle($this->command($request, $id, null));

        return $this->successResponse($this->present($code), $this->message('interval_saved'), 201);
    }

    #[OA\Put(path: '/api/v1/tax-engine/vat-rates/{id}/intervals/{intervalId}', operationId: 'taxEngineVatRateIntervalUpdate', summary: 'Change a validity interval of a VAT code', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Interval saved')])]
    public function updateInterval(string $id, string $intervalId, SaveVatRateIntervalRequest $request, SaveVatRateIntervalHandler $handler): JsonResponse
    {
        Gate::authorize('update', VatCode::class);

        $code = $handler->handle($this->command($request, $id, $intervalId));

        return $this->successResponse($this->present($code), $this->message('interval_saved'));
    }

    #[OA\Delete(path: '/api/v1/tax-engine/vat-rates/intervals/{intervalId}', operationId: 'taxEngineVatRateIntervalDelete', summary: 'Delete a validity interval of a company VAT code', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Interval deleted')])]
    public function destroyInterval(string $intervalId, DeleteVatRateIntervalHandler $handler): JsonResponse
    {
        Gate::authorize('delete', VatCode::class);

        $handler->handle(new DeleteVatRateIntervalCommand($intervalId));

        return $this->successResponse(null, $this->message('interval_deleted'));
    }

    private function command(SaveVatRateIntervalRequest $request, string $codeId, ?string $intervalId): SaveVatRateIntervalCommand
    {
        return new SaveVatRateIntervalCommand(
            vatCodeId: $codeId,
            validFromDate: (string) $request->input('valid_from_date'),
            validToDate: $request->input('valid_to_date') ?: null,
            percentageRate: number_format((float) $request->input('percentage_rate'), 3, '.', ''),
            estvFormCodeCh: $request->input('estv_form_code_ch') ?: null,
            sdiNaturaCodeIt: $request->input('sdi_natura_code_it') ?: null,
            intervalId: $intervalId,
            closePrevious: $request->boolean('close_previous'),
            actorUserId: $this->userId(),
        );
    }

    /**
     * @return array<string, mixed>
     */
    private function present(VatCode $code): array
    {
        return [
            'id' => (string) $code->id,
            'code' => $code->code,
            'country_jurisdiction' => $code->country_jurisdiction,
            'tax_category' => $code->tax_category->value,
            'is_global' => $code->tenant_id === null,
            'intervals' => $code->intervals->map(static fn ($interval): array => [
                'id' => (string) $interval->id,
                'valid_from_date' => $interval->valid_from_date->toDateString(),
                'valid_to_date' => $interval->valid_to_date?->toDateString(),
                'percentage_rate' => (string) $interval->percentage_rate,
                'estv_form_code_ch' => $interval->estv_form_code_ch,
                'sdi_natura_code_it' => $interval->sdi_natura_code_it,
            ])->values()->all(),
        ];
    }
}
