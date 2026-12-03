<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use DOMDocument;
use DOMElement;
use DOMXPath;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddMandateEvent;
use Modules\Treasury\Models\SedaMessage;

/**
 * SEDA (SEPA Electronic Database Alignment): the messages that keep the mandate registry of the creditor aligned with the
 * debtor bank. Outgoing requests are mandate initiation (`pain.009`, activation), amendment (`pain.010`, modification)
 * and cancellation (`pain.011`); the bank answers with a mandate acceptance report (`pain.012`), imported here.
 *
 * The messages carry the elements the alignment needs (mandate identifier, scheme, creditor and debtor, accounts, the
 * original values of an amendment, the reason of a cancellation); the bank-specific envelope is added by the channel that
 * transmits them.
 */
final readonly class SedaAlignmentService
{
    private const array NAMESPACES = [
        SedaMessage::ACTIVATION => ['pain.009.001.01', 'MndtInitnReq'],
        SedaMessage::MODIFICATION => ['pain.010.001.01', 'MndtAmdmntReq'],
        SedaMessage::CANCELLATION => ['pain.011.001.01', 'MndtCxlReq'],
    ];

    public function __construct(private SddMandateService $mandates) {}

    /**
     * @return Collection<int, SedaMessage>
     */
    public function history(?string $mandateId = null): Collection
    {
        return SedaMessage::query()
            ->when($mandateId, fn ($query, string $value) => $query->where('mandate_id', $value))
            ->latest('created_at')
            ->limit(500)
            ->get();
    }

    /**
     * Creates the request that aligns the debtor bank with the current state of the mandate.
     *
     * @throws ValidationException when the request does not fit the state of the mandate
     */
    public function request(SddMandate $mandate, string $type, ?string $reason, ?string $userId): SedaMessage
    {
        $this->assertAllowed($mandate, $type);

        return DB::transaction(function () use ($mandate, $type, $reason, $userId): SedaMessage {
            $reference = 'SEDA'.CarbonImmutable::now()->format('YmdHis').strtoupper(Str::random(8));
            $message = SedaMessage::create([
                'tenant_id' => $mandate->tenant_id,
                'mandate_id' => $mandate->id,
                'direction' => SedaMessage::OUTBOUND,
                'message_type' => $type,
                'status' => SedaMessage::PENDING,
                'reference' => $reference,
                'payload' => $this->build($mandate, $type, $reference, $reason),
                'created_by' => $userId,
            ]);

            if ($type !== SedaMessage::CANCELLATION) {
                $mandate->update(['seda_status' => SddMandate::SEDA_PENDING]);
            }

            $this->mandates->log($mandate, SddMandateEvent::SEDA_SENT, ['type' => $type, 'reference' => $reference], $userId);

            return $message;
        });
    }

    /**
     * Imports a mandate acceptance report (pain.012): each answer settles the pending request it refers to.
     *
     * @return array{accepted: int, rejected: int, unmatched: list<string>}
     *
     * @throws ValidationException when the file is not a mandate acceptance report
     */
    public function importResponse(string $xml, ?string $userId): array
    {
        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);

        try {
            $loaded = preg_match('/<!(DOCTYPE|ENTITY)/i', $xml) !== 1 && $document->loadXML(ltrim($xml, "\xEF\xBB\xBF \t\r\n"), LIBXML_NONET);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        if (! $loaded) {
            throw ValidationException::withMessages(['file' => __('treasury_sdd.errors.seda_file_invalid')]);
        }

        $xpath = new DOMXPath($document);
        $nodes = $xpath->query("//*[local-name()='UndrlygAccptncDtls']");

        if ($nodes === false || $nodes->length === 0) {
            throw ValidationException::withMessages(['file' => __('treasury_sdd.errors.seda_file_invalid')]);
        }

        $result = ['accepted' => 0, 'rejected' => 0, 'unmatched' => []];

        foreach ($nodes as $node) {
            if (! $node instanceof DOMElement) {
                continue;
            }

            $reference = $this->text($xpath, ".//*[local-name()='OrgnlMsgInf']/*[local-name()='MsgId'] | .//*[local-name()='OrgnlMsgId']", $node);
            $accepted = strtolower((string) $this->text($xpath, ".//*[local-name()='Accptd']", $node)) === 'true';
            $code = $this->text($xpath, ".//*[local-name()='RjctRsn']//*[local-name()='Cd']", $node);
            $request = $reference === null ? null : SedaMessage::query()->where('reference', $reference)->where('direction', SedaMessage::OUTBOUND)->first();

            if ($request === null) {
                $result['unmatched'][] = (string) $reference;

                continue;
            }

            $this->settle($request, $accepted, $code, $xml, $userId);
            $result[$accepted ? 'accepted' : 'rejected']++;
        }

        return $result;
    }

    /**
     * Records the answer of the debtor bank to a request.
     */
    public function settle(SedaMessage $request, bool $accepted, ?string $code, ?string $payload, ?string $userId): SedaMessage
    {
        return DB::transaction(function () use ($request, $accepted, $code, $payload, $userId): SedaMessage {
            $request = SedaMessage::query()->lockForUpdate()->findOrFail($request->id);

            if ($request->status !== SedaMessage::PENDING) {
                return $request;
            }

            $request->update([
                'status' => $accepted ? SedaMessage::ACCEPTED : SedaMessage::REJECTED,
                'response_code' => $code,
                'processed_at' => CarbonImmutable::now(),
            ]);
            SedaMessage::create([
                'tenant_id' => $request->tenant_id,
                'mandate_id' => $request->mandate_id,
                'direction' => SedaMessage::INBOUND,
                'message_type' => SedaMessage::RESPONSE,
                'status' => $accepted ? SedaMessage::ACCEPTED : SedaMessage::REJECTED,
                'reference' => $request->reference,
                'response_code' => $code,
                'payload' => $payload,
                'processed_at' => CarbonImmutable::now(),
                'created_by' => $userId,
            ]);

            $mandate = SddMandate::query()->find($request->mandate_id);

            if ($mandate !== null && $request->message_type !== SedaMessage::CANCELLATION) {
                $mandate->update(['seda_status' => $accepted ? SddMandate::SEDA_CONFIRMED : SddMandate::SEDA_REJECTED]);
                $this->mandates->log($mandate, SddMandateEvent::SEDA_RESPONSE, ['reference' => $request->reference, 'accepted' => $accepted, 'code' => $code], $userId);
            }

            return $request->refresh();
        });
    }

    /**
     * @throws ValidationException
     */
    private function assertAllowed(SddMandate $mandate, string $type): void
    {
        $allowed = match ($type) {
            SedaMessage::ACTIVATION => $mandate->status === SddMandate::ACTIVE && $mandate->seda_status !== SddMandate::SEDA_CONFIRMED && $mandate->seda_status !== SddMandate::SEDA_PENDING,
            SedaMessage::MODIFICATION => in_array($mandate->status, [SddMandate::ACTIVE, SddMandate::SUSPENDED], true) && $mandate->amendment_count > 0 && $mandate->seda_status !== SddMandate::SEDA_PENDING,
            SedaMessage::CANCELLATION => in_array($mandate->status, [SddMandate::REVOKED, SddMandate::EXPIRED], true),
            default => false,
        };

        if (! $allowed) {
            throw ValidationException::withMessages(['type' => __('treasury_sdd.errors.seda_not_allowed', ['type' => $type])]);
        }
    }

    private function build(SddMandate $mandate, string $type, string $reference, ?string $reason): string
    {
        [$version, $root] = self::NAMESPACES[$type];
        $namespace = 'urn:iso:std:iso:20022:tech:xsd:'.$version;
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $document = $dom->createElementNS($namespace, 'Document');
        $dom->appendChild($document);
        $body = $this->child($dom, $document, $namespace, $root);
        $header = $this->child($dom, $body, $namespace, 'GrpHdr');
        $this->child($dom, $header, $namespace, 'MsgId', $reference);
        $this->child($dom, $header, $namespace, 'CreDtTm', CarbonImmutable::now()->format('Y-m-d\TH:i:s'));
        $this->child($dom, $this->child($dom, $header, $namespace, 'InitgPty'), $namespace, 'Nm', $this->creditorName($mandate));

        $detail = $this->child($dom, $body, $namespace, match ($type) {
            SedaMessage::ACTIVATION => 'Mndt',
            SedaMessage::MODIFICATION => 'UndrlygAmdmntDtls',
            default => 'UndrlygCxlDtls',
        });

        if ($type === SedaMessage::CANCELLATION) {
            $this->child($dom, $detail, $namespace, 'OrgnlMndtId', $mandate->mandate_reference);
            $this->child($dom, $this->child($dom, $detail, $namespace, 'CxlRsn'), $namespace, 'AddtlInf', mb_substr((string) ($reason ?? $mandate->revocation_reason ?? $mandate->status), 0, 105));

            return (string) $dom->saveXML();
        }

        $target = $type === SedaMessage::MODIFICATION ? $this->child($dom, $detail, $namespace, 'Mndt') : $detail;
        $this->child($dom, $target, $namespace, 'MndtId', $mandate->mandate_reference);
        $this->child($dom, $this->child($dom, $target, $namespace, 'Tp'), $namespace, 'LclInstrm', $mandate->scheme);
        $this->child($dom, $target, $namespace, 'DtOfSgntr', $mandate->signature_date->toDateString());
        $this->child($dom, $target, $namespace, 'SeqTp', $mandate->sequence_mode === SddMandate::ONE_OFF ? 'OOFF' : 'RCUR');
        $this->child($dom, $this->child($dom, $target, $namespace, 'Dbtr'), $namespace, 'Nm', $mandate->debtor_name);
        $this->child($dom, $this->child($dom, $this->child($dom, $target, $namespace, 'DbtrAcct'), $namespace, 'Id'), $namespace, 'IBAN', $mandate->debtor_iban);

        if ($mandate->creditor_identifier !== null) {
            $this->child($dom, $target, $namespace, 'CdtrSchmeId', $mandate->creditor_identifier);
        }

        if ($type === SedaMessage::MODIFICATION) {
            $original = $this->child($dom, $detail, $namespace, 'OrgnlMndt');
            $this->child($dom, $original, $namespace, 'OrgnlMndtId', (string) ($mandate->previous_mandate_reference ?? $mandate->mandate_reference));

            if ($mandate->previous_debtor_iban !== null) {
                $this->child($dom, $this->child($dom, $this->child($dom, $original, $namespace, 'OrgnlDbtrAcct'), $namespace, 'Id'), $namespace, 'IBAN', $mandate->previous_debtor_iban);
            }
        }

        return (string) $dom->saveXML();
    }

    private function creditorName(SddMandate $mandate): string
    {
        return (string) Tenant::query()->whereKey($mandate->tenant_id)->value('legal_name');
    }

    private function child(DOMDocument $dom, DOMElement $parent, string $namespace, string $name, ?string $value = null): DOMElement
    {
        $element = $dom->createElementNS($namespace, $name);

        if ($value !== null) {
            $element->appendChild($dom->createTextNode($value));
        }

        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMXPath $xpath, string $query, DOMElement $context): ?string
    {
        $nodes = $xpath->query($query, $context);
        $value = $nodes !== false && $nodes->length > 0 ? trim((string) $nodes->item(0)?->textContent) : '';

        return $value === '' ? null : $value;
    }
}
