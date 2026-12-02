<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessageAttachment;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReceipt;

/**
 * Full certified message: envelope proof, signature verdict, receipts, deadlines, attachments and preservation.
 *
 * @mixin CertifiedMessage
 */
final class MessageDetailResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $receipts = $this->receipts;

        return (new MessageResource($this->resource))->toArray($request) + [
            'message_id' => $this->message_id,
            'pec_message_id' => $this->pec_message_id,
            'thread_id' => $this->thread_id,
            'headers' => (object) ($this->headers ?? []),
            'body_text' => $this->body_text,
            'tax_id' => $this->tax_id,
            'case_reference' => $this->case_reference,
            'summary' => $this->summary,
            'acknowledged_at' => $this->acknowledged_at?->toIso8601String(),
            'taken_charge_at' => $this->taken_charge_at?->toIso8601String(),
            'daticert' => $this->daticert,
            'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details,
            'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256],
            'receipts' => $receipts->map(static fn (CertifiedReceipt $receipt): array => [
                'id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(),
                'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer,
                'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value,
            ])->values()->all(),
            'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request),
            'attachments' => $this->attachments->map(static fn (CertifiedMessageAttachment $file): array => [
                'id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256,
                'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value,
            ])->values()->all(),
            'preservation' => [
                'state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id,
                'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash,
            ],
            'timeline' => $this->timeline($receipts->all()),
        ];
    }

    /**
     * Acceptance -> delivery -> read / failure -> preservation, from the receipts and the preservation state.
     *
     * @param  list<CertifiedReceipt>  $receipts
     * @return list<array{key: string, at: ?string}>
     */
    private function timeline(array $receipts): array
    {
        $steps = [];

        foreach ($receipts as $receipt) {
            $key = match (true) {
                $receipt->receipt_type->isAcceptance() => 'accepted',
                $receipt->receipt_type->isDelivery() => 'delivered',
                $receipt->receipt_type->isFailure() => 'failed',
                default => 'read',
            };
            $steps[] = ['key' => $key, 'at' => $receipt->issued_at?->toIso8601String()];
        }

        if ($this->preservation_state === PreservationState::Preserved) {
            $steps[] = ['key' => 'preserved', 'at' => $this->preserved_at?->toIso8601String()];
        }

        return $steps;
    }
}
