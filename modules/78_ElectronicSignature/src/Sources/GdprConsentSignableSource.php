<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Sources;

use Illuminate\Database\Eloquent\Model;
use Modules\CRM\Models\Consent;
use Modules\CRM\Services\ConsentService;
use Modules\ElectronicSignature\Contracts\SignableDocumentSource;
use Modules\ElectronicSignature\DTOs\SignableDocument;
use Modules\ElectronicSignature\Enums\SignableType;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureEnvelope;
use Modules\ElectronicSignature\Services\SignatureTextResolver;
use Modules\ElectronicSignature\Services\SimpleDocumentRenderer;

/**
 * GDPR consents (art. 7 GDPR, art. 6 FADP): the document states the consent a contact is asked to give for a channel and
 * a purpose, taken from an existing consent record. The consent log is append-only, so a completed signature appends a
 * new granted record that carries the verification code of the envelope and the hash of the signed document as evidence;
 * a declined or expired envelope changes nothing.
 */
final class GdprConsentSignableSource implements SignableDocumentSource
{
    public function __construct(
        private readonly SimpleDocumentRenderer $renderer,
        private readonly SignatureTextResolver $texts,
        private readonly ConsentService $consents,
    ) {}

    public function type(): SignableType
    {
        return SignableType::GdprConsent;
    }

    public function find(string $id): ?Model
    {
        return Consent::query()->whereNotNull('contact_id')->find($id);
    }

    public function document(Model $record, string $locale): SignableDocument
    {
        if (! $record instanceof Consent) {
            throw new SignatureException('document_not_found', 404);
        }

        $t = fn (string $key, array $replace = []): string => $this->texts->text($key, $locale, $replace, $record->tenant_id);
        $contact = $record->contact;
        $name = $contact === null ? '' : trim((string) ($contact->company_name ?: $contact->first_name.' '.$contact->last_name));

        $pdf = $this->renderer->render(
            $t('signatures.doc.gdprConsent'),
            [
                [$t('signatures.doc.subject'), $name],
                [$t('signatures.doc.channel'), (string) $record->channel],
                [$t('signatures.doc.purpose'), (string) $record->purpose],
                [$t('signatures.doc.date'), now()->format('d.m.Y')],
            ],
            [],
            [$t('signatures.doc.gdprStatement', ['name' => $name, 'channel' => (string) $record->channel, 'purpose' => (string) $record->purpose])],
            $t('signatures.doc.footer'),
        );

        return new SignableDocument($pdf, (string) $record->id, '0', 'CHF', fileName: 'gdpr-consent-'.$record->id.'.pdf');
    }

    public function onCompleted(Model $record, SignatureEnvelope $envelope): void
    {
        if (! $record instanceof Consent) {
            return;
        }

        $this->consents->record((string) $record->tenant_id, [
            'contact_id' => $record->contact_id,
            'channel' => (string) $record->channel,
            'purpose' => (string) $record->purpose,
            'status' => Consent::Granted,
            'source' => 'api',
            'captured_at' => ($envelope->completed_at ?? now())->toIso8601String(),
            'evidence' => 'esignature:'.$envelope->verification_code.';sha256:'.(string) $envelope->signed_sha256,
        ], $envelope->created_by);
    }

    public function onDeclined(Model $record, SignatureEnvelope $envelope): void {}

    public function onExpired(Model $record, SignatureEnvelope $envelope): void {}
}
