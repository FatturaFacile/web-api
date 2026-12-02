<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Collection;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Infrastructure\Storage\EnvelopeStore;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\DigitalPreservation\Application\DTOs\PreservationCandidate;

/**
 * Feeds the digital preservation (Mod 025, conservazione sostitutiva) with the cryptographic bundle of the certified messages that are waiting for it:
 * the original .eml, daticert.xml, the S/MIME signature (.p7s), the receipts and a custody manifest (hashes, signature verdict, receipts timeline,
 * deadlines and the workflow of the act). Every file of a message is one document of the batch.
 */
final class CertifiedMailPreservationSource
{
    public function __construct(private readonly EnvelopeStore $store) {}

    /**
     * @param  list<string>|null  $onlyIds  restrict to these messages
     * @return Collection<int, PreservationCandidate>
     */
    public function candidates(CarbonInterface $from, CarbonInterface $to, ?array $onlyIds = null): Collection
    {
        $out = collect();
        $messages = CertifiedMessage::query()
            ->where('preservation_state', PreservationState::Pending->value)
            ->whereBetween('received_at', [$from->copy()->startOfDay(), $to->copy()->endOfDay()])
            ->when($onlyIds !== null, static fn ($query) => $query->whereIn('id', $onlyIds ?? []))
            ->with(['receipts', 'deadlines', 'account'])
            ->orderBy('received_at')
            ->get();

        foreach ($messages as $message) {
            foreach ($this->files($message) as $file) {
                $out->push($file);
            }
        }

        return $out;
    }

    /**
     * SHA-256 of the whole bundle: the hashes of the files in a fixed order. Recorded as the preservation hash of the message.
     */
    public function bundleHash(CertifiedMessage $message): string
    {
        $parts = array_filter([$message->eml_sha256, $message->postacert_sha256, $message->daticert_sha256, $message->signature_sha256]);

        foreach ($message->receipts as $receipt) {
            $parts[] = (string) $receipt->raw_sha256;
        }

        return hash('sha256', implode("\n", $parts));
    }

    /**
     * @return list<PreservationCandidate>
     */
    private function files(CertifiedMessage $message): array
    {
        $date = ($message->received_at ?? $message->created_at)->toDateString();
        $swiss = $message->provider_type->isSwissPlatform();
        $base = [
            'standard' => $swiss ? 'CH-ZertES-OEl-LP' : 'PEC-DPR-68-2005',
            'sender' => ['name' => (string) $message->from_address, 'tax_id' => (string) $message->tax_id],
            'recipient' => ['name' => (string) data_get($message, 'account.address', ''), 'tax_id' => ''],
            'signature' => ['signed' => $message->signature_path !== null, 'format' => 'S/MIME', 'outcome' => strtoupper($message->signature_status->value)],
            'formation_date' => ($message->received_at ?? $message->created_at)->toIso8601String(),
        ];
        $files = [];
        $index = 0;
        $add = function (string $name, string $mime, ?string $content, string $type) use (&$files, &$index, $message, $date, $base): void {
            if ($content === null || $content === '') {
                return;
            }

            $index++;
            $files[] = new PreservationCandidate(
                'certified_message', (string) $message->getKey(), $name, $mime, $content, $type, $message->pec_message_id ?? $message->message_id, $date,
                $message->from_address, $message->tax_id,
                $base + [
                    'agid_type' => $type,
                    'id_doc' => 'DOC-CM-'.substr((string) $message->getKey(), 0, 13).'-'.$index,
                    'subject' => mb_substr((string) $message->subject, 0, 200).' ('.$name.')',
                ],
            );
        };

        $add('message.eml', 'message/rfc822', $this->read($message->eml_path), 'POSTA_ELETTRONICA_CERTIFICATA');
        $add('daticert.xml', 'application/xml', $this->read($message->daticert_path), 'DATICERT_PEC');
        $add('smime.p7s', 'application/pkcs7-signature', $this->read($message->signature_path), 'FIRMA_SMIME_PEC');

        foreach ($message->receipts as $receipt) {
            $add('receipt-'.$receipt->receipt_type->value.'-'.substr((string) $receipt->getKey(), 0, 8).'.eml', 'message/rfc822', $this->read($receipt->raw_path), $swiss ? 'RICEVUTA_PIATTAFORMA_CH' : 'RICEVUTA_PEC');
        }

        $add('custody-manifest.json', 'application/json', $this->manifest($message), 'REGISTRO_CUSTODIA_PEC');

        return $files;
    }

    private function read(?string $path): ?string
    {
        return $path === null ? null : $this->store->get($path);
    }

    private function manifest(CertifiedMessage $message): string
    {
        return (string) json_encode([
            'message' => [
                'id' => (string) $message->getKey(), 'message_id' => $message->message_id, 'pec_message_id' => $message->pec_message_id, 'direction' => $message->direction->value,
                'provider' => $message->provider_type->value, 'subject' => $message->subject, 'from' => $message->from_address, 'to' => $message->to_addresses,
                'received_at' => $message->received_at?->toIso8601String(),
            ],
            'hashes' => ['eml' => $message->eml_sha256, 'postacert' => $message->postacert_sha256, 'daticert' => $message->daticert_sha256, 'signature' => $message->signature_sha256],
            'signature' => $message->signature_details,
            'receipts' => $message->receipts->map(static fn ($receipt): array => [
                'type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'issuer' => $receipt->issuer,
                'sha256' => $receipt->raw_sha256, 'signature' => $receipt->signature_status->value, 'proof_token' => $receipt->proof_token,
            ])->all(),
            'analysis' => $message->analysis,
            'deadlines' => $message->deadlines->map(static fn ($deadline): array => [
                'rule' => $deadline->rule_code, 'start_date' => $deadline->start_date->toDateString(), 'due_at' => $deadline->due_at->toIso8601String(),
                'status' => $deadline->status, 'resolved_at' => $deadline->resolved_at?->toIso8601String(),
            ])->all(),
            'workflow' => [
                'triage_status' => $message->triage_status->value, 'assigned_user_id' => $message->assigned_user_id, 'taken_charge_at' => $message->taken_charge_at?->toIso8601String(),
                'acknowledged_by' => $message->acknowledged_by, 'escalation_level' => $message->escalation_level,
            ],
            'generated_at' => now()->toIso8601String(),
        ], JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES);
    }
}
