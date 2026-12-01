<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PublicAdministration\Application\Services\PaDictionary;
use Modules\PublicAdministration\Application\Services\PaInvoiceGuard;
use Modules\PublicAdministration\Application\Services\PaInvoiceValidator;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;
use Modules\PublicAdministration\Http\Controllers\Concerns\InteractsWithPublicAdministration;
use Modules\PublicAdministration\Http\Requests\PreviewSplitPaymentRequest;
use Modules\PublicAdministration\Models\IpaOffice;
use OpenApi\Attributes as OA;

/**
 * The pre-flight of an invoice to a public administration (IPA, CIG / CUP, split payment, NSO reference and the official FatturaPA schema) and the live split
 * payment summary of the invoice form.
 */
final class InvoiceValidationController extends Controller
{
    use ApiResponse;
    use InteractsWithPublicAdministration;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/public-administration/invoices/{invoice}/validation', operationId: 'publicAdministrationInvoiceValidation', summary: 'Check an invoice against the public administration rules and the FatturaPA schema before it is sent to SDI', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'invoice', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'valid, format, issues (code, field, line, message) and schema errors'), new OA\Response(response: 404, description: 'Invoice not found')])]
    public function validation(string $invoice, PaInvoiceValidator $validator): JsonResponse
    {
        $model = Invoice::query()->findOrFail($invoice);
        Gate::authorize('view', $model);

        $result = $validator->validate($model);

        return $this->successResponse($result, $this->message($result['valid'] ? 'invoice_valid' : 'invoice_blocked'));
    }

    #[OA\Post(path: '/api/v1/public-administration/split-payment/preview', operationId: 'publicAdministrationSplitPaymentPreview', summary: 'Whether the split payment applies to a sale and the net payable of the document', security: self::SECURITY, tags: ['Public administration'], responses: [new OA\Response(response: 200, description: 'applies, reason, split payment VAT and net payable'), new OA\Response(response: 422, description: 'Invalid figures')])]
    public function splitPaymentPreview(PreviewSplitPaymentRequest $request, SplitPaymentPolicy $policy, PaDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', IpaOffice::class);

        $contact = Contact::query()->findOrFail((string) $request->validated('contact_id'));
        $isPa = PaInvoiceGuard::isPublicAdministration($contact);
        $hasVat = collect((array) $request->validated('items'))->contains(static fn (array $item): bool => (float) $item['tax_rate'] > 0.0);
        $office = PaCodeValidator::isValidIpaCode($contact->sdi_code) ? IpaOffice::query()->where('office_code', PaCodeValidator::normalize($contact->sdi_code))->first() : null;
        $decision = $policy->decide($isPa, (bool) $request->validated('reverse_charge', false), $hasVat, (bool) $request->validated('withholding_tax_enabled', false), $office?->split_payment_applicable);

        $gross = number_format((float) $request->validated('total_gross'), 2, '.', '');
        $vat = number_format((float) $request->validated('total_tax'), 2, '.', '');
        $withholding = number_format((float) $request->validated('withholding_amount', 0), 2, '.', '');

        return $this->successResponse([
            'public_administration' => $isPa,
            'applies' => $decision['applies'],
            'reason' => $decision['reason'],
            'reason_label' => $decision['reason'] !== null ? $dictionary->text('PA.SPLIT.REASON.'.$decision['reason']) : null,
            'total_gross' => $gross,
            'split_payment_vat' => $decision['applies'] ? $vat : '0.00',
            'withholding_amount' => $withholding,
            'net_payable' => $policy->netPayable($gross, $vat, $withholding, $decision['applies']),
        ], $this->message('loaded'));
    }
}
