<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\FiscalEngine\Engines\FiscalEngineFactory;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;
use Modules\FiscalEngine\Http\Requests\FiscalEngineQueryRequest;
use Modules\FiscalEngine\Http\Requests\XmlPreflightRequest;
use Modules\FiscalEngine\Xml\XmlPreflightPipeline;
use Modules\FiscalEngine\Xml\XmlSchemaValidatorRegistry;
use OpenApi\Attributes as OA;

/**
 * Read endpoints of the country engines (rates, stamp duty and withholding by supply date) and the schema preflight check.
 */
final class FiscalEngineController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly FiscalEngineFactory $engines) {}

    #[OA\Get(path: '/api/v1/fiscal-engine/countries', operationId: 'fiscalEngineCountries', summary: 'Countries with a fiscal engine', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Country codes')])]
    public function countries(): JsonResponse
    {
        return $this->successResponse($this->engines->countries(), __('fiscal_engine.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal-engine/{country}/vat-rates', operationId: 'fiscalEngineVatRates', summary: 'VAT rates in force on a supply date', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Rates by code')])]
    public function vatRates(string $country, FiscalEngineQueryRequest $request): JsonResponse
    {
        $on = $this->date($request);

        return $this->successResponse(['country' => strtoupper($country), 'on' => $on->toDateString(), 'rates' => $this->engines->for($country)->vatRates($on)], __('fiscal_engine.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal-engine/{country}/stamp-duty', operationId: 'fiscalEngineStampDuty', summary: 'Stamp duty on a document without VAT', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Stamp duty result')])]
    public function stampDuty(string $country, FiscalEngineQueryRequest $request): JsonResponse
    {
        $on = $this->date($request);

        return $this->successResponse($this->engines->for($country)->stampDuty((string) $request->validated('amount', '0'), $on) + ['country' => strtoupper($country), 'on' => $on->toDateString()], __('fiscal_engine.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal-engine/{country}/withholding', operationId: 'fiscalEngineWithholding', summary: 'Tax withheld at source on a gross amount', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Withholding result'), new OA\Response(response: 422, description: 'No rule for the code and date')])]
    public function withholding(string $country, FiscalEngineQueryRequest $request): JsonResponse
    {
        $on = $this->date($request);
        $code = (string) $request->validated('code', $this->defaultWithholdingCode($country));

        return $this->successResponse($this->engines->for($country)->withholding((string) $request->validated('amount', '0'), $code, $on) + ['country' => strtoupper($country), 'on' => $on->toDateString()], __('fiscal_engine.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal-engine/xml-schemas', operationId: 'fiscalEngineXmlSchemas', summary: 'Schemas the preventive XML pipeline can check', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Schema identifiers')])]
    public function xmlSchemas(XmlSchemaValidatorRegistry $registry): JsonResponse
    {
        return $this->successResponse(array_map(static fn (string $schema): array => ['schema' => $schema, 'version' => $registry->get($schema)->version()], $registry->schemas()), __('fiscal_engine.messages.loaded'));
    }

    #[OA\Post(path: '/api/v1/fiscal-engine/xml-preflight', operationId: 'fiscalEngineXmlPreflight', summary: 'Check an XML document against its schema without signing or sending it', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Preflight report'), new OA\Response(response: 422, description: 'Schema not recognised')])]
    public function preflight(XmlPreflightRequest $request, XmlPreflightPipeline $pipeline): JsonResponse
    {
        $xml = (string) $request->validated('xml');
        $schema = $request->validated('schema') ?: $pipeline->detect($xml);

        if ($schema === null) {
            throw FiscalEngineException::because('xml_schema_undetected');
        }

        return $this->successResponse($pipeline->check($schema, $xml)->toArray(), __('fiscal_engine.messages.preflight_done'));
    }

    private function date(FiscalEngineQueryRequest $request): CarbonImmutable
    {
        return CarbonImmutable::parse((string) $request->validated('on', now()->toDateString()))->startOfDay();
    }

    private function defaultWithholdingCode(string $country): string
    {
        return strtoupper($country) === 'CH' ? 'verrechnungssteuer' : 'ritenuta_professionisti';
    }
}
