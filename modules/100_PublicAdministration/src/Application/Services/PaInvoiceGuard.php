<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Contact;
use App\Models\Invoice;
use Modules\PublicAdministration\Domain\Enums\IpaLookupStatus;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Domain\Services\PaTraceabilityEvaluator;
use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;
use Modules\PublicAdministration\Domain\ValueObjects\PaIssue;

/**
 * The checks an invoice to a public administration (FatturaPA FPA12) must pass before it is built, signed and transmitted: a Codice Univoco Ufficio verified
 * against the IPA registry, the CIG / CUP traceability of L. 136/2010 (header and lines, or a statutory exemption), split payment (or its exemption), and the
 * order reference the SSN entities require. It never changes the invoice: it only lists what blocks it.
 */
final class PaInvoiceGuard
{
    public function __construct(
        private readonly IpaRegistry $registry,
        private readonly PaTraceabilityEvaluator $traceability,
        private readonly SplitPaymentPolicy $splitPayment,
    ) {}

    /**
     * Whether the document is addressed to a public administration: a flagged customer or one with a six character office code.
     */
    public function appliesTo(Invoice $invoice): bool
    {
        $contact = $invoice->contact;

        return $contact !== null && self::isPublicAdministration($contact);
    }

    public static function isPublicAdministration(Contact $contact): bool
    {
        return (bool) $contact->is_public_administration || strlen(trim((string) $contact->sdi_code)) === 6;
    }

    /**
     * @return list<PaIssue>
     */
    public function issues(Invoice $invoice): array
    {
        if (! $this->appliesTo($invoice)) {
            return [];
        }

        $invoice->loadMissing(['contact', 'items']);
        $contact = $invoice->contact;

        $issues = [...$this->recipientIssues($contact)];
        $issues = [...$issues, ...$this->traceability->evaluate(
            $invoice->pa_cig,
            $invoice->pa_cup,
            $invoice->pa_cig_exemption_reason,
            $invoice->items->map(static fn ($item): array => ['cig' => $item->pa_cig, 'cup' => $item->pa_cup])->values()->all(),
            (bool) config('public_administration.require_cup', true),
        )];

        $issues = [...$issues, ...$this->splitPaymentIssues($invoice, $contact)];

        if ($contact->is_healthcare_entity && $invoice->nso_order_id === null && PaCodeValidator::isBlank($invoice->pa_reference_id)) {
            $issues[] = new PaIssue('nso_reference_missing', 'nso_order_id');
        }

        return $issues;
    }

    /**
     * @return list<PaIssue>
     */
    private function recipientIssues(Contact $contact): array
    {
        $code = PaCodeValidator::normalize($contact->sdi_code);

        if ($code === '') {
            return [new PaIssue('ipa_code_missing', 'contact.sdi_code')];
        }

        if (! PaCodeValidator::isValidIpaCode($code)) {
            return [new PaIssue('ipa_code_format', 'contact.sdi_code', null, ['code' => $code])];
        }

        $result = $this->registry->lookup($code);

        return match ($result->status) {
            IpaLookupStatus::Verified => [],
            IpaLookupStatus::NotFound => [new PaIssue('ipa_not_found', 'contact.sdi_code', null, ['code' => $code])],
            IpaLookupStatus::Inactive => [new PaIssue('ipa_inactive', 'contact.sdi_code', null, ['code' => $code])],
            IpaLookupStatus::Unavailable => $this->registry->withinGrace($contact) && $contact->sdi_code === $code
                ? []
                : [new PaIssue('ipa_unavailable', 'contact.sdi_code', null, ['code' => $code])],
        };
    }

    /**
     * Split payment is a statutory duty on a sale to a public administration. Turning it off needs one of the cases the law excludes, recorded on the invoice.
     *
     * @return list<PaIssue>
     */
    private function splitPaymentIssues(Invoice $invoice, Contact $contact): array
    {
        if ($invoice->split_payment) {
            return [];
        }

        $hasVat = $invoice->items->contains(static fn ($item): bool => (float) $item->tax_rate > 0.0);
        $decision = $this->splitPayment->decide(true, (bool) $invoice->reverse_charge, $hasVat, (bool) $invoice->withholding_tax_enabled);

        if (! $decision['applies'] || ! PaCodeValidator::isBlank($invoice->pa_split_payment_exemption)) {
            return [];
        }

        return [new PaIssue('split_payment_required', 'split_payment')];
    }
}
