<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use DateTimeImmutable;
use Illuminate\Support\Carbon;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\ParsedDaticert;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\SignatureVerification;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReceipt;

/**
 * Legal proof receipts of a message: PEC receipts (acceptance, delivery, delivery failure, virus detection, ...) with their parsed daticert.xml and signature
 * verdict, and the receipts of the Swiss recognized platforms with their proof token. A receipt is recorded once (same type and receipt message).
 */
final class ReceiptService
{
    /**
     * @param  array{raw_path?: ?string, raw_sha256?: ?string, receipt_message_id?: ?string, proof_token?: ?string, identifier?: ?string, issuer?: ?string, error_code?: ?string, delivery_mode?: ?string, daticert?: ?array<string, mixed>}  $attributes
     */
    public function record(CertifiedMessage $message, ReceiptType $type, ?DateTimeImmutable $issuedAt, ?SignatureVerification $signature = null, array $attributes = []): CertifiedReceipt
    {
        $messageId = $attributes['receipt_message_id'] ?? null;
        // Instants are stored in the application time zone: a datetime value is written as its wall clock.
        $issuedAt = $issuedAt === null ? null : Carbon::instance($issuedAt)->setTimezone((string) config('app.timezone', 'UTC'));
        $existing = CertifiedReceipt::query()
            ->where('certified_message_id', $message->getKey())->where('receipt_type', $type->value)
            ->when($messageId !== null, static fn ($query) => $query->where('receipt_message_id', $messageId))
            ->first();

        if ($existing !== null) {
            return $existing;
        }

        $receipt = new CertifiedReceipt([
            'tenant_id' => $message->tenant_id,
            'certified_message_id' => $message->getKey(),
            'receipt_type' => $type,
            'provider_type' => $message->provider_type,
            'issued_at' => $issuedAt,
            'identifier' => $attributes['identifier'] ?? null,
            'receipt_message_id' => $messageId,
            'error_code' => $attributes['error_code'] ?? null,
            'delivery_mode' => $attributes['delivery_mode'] ?? null,
            'issuer' => $attributes['issuer'] ?? null,
            'proof_token' => $attributes['proof_token'] ?? null,
            'daticert' => $attributes['daticert'] ?? null,
            'raw_path' => $attributes['raw_path'] ?? null,
            'raw_sha256' => $attributes['raw_sha256'] ?? null,
            'signature_status' => $signature === null ? SignatureStatus::MissingSignature : $signature->status,
            'signature_details' => $signature?->toArray(),
        ]);
        $receipt->save();

        $this->refreshStatus($message);

        return $receipt;
    }

    /**
     * @return array{type: ReceiptType, attributes: array<string, mixed>}|null the receipt a daticert.xml of the PEC provider describes
     */
    public function fromDaticert(ParsedDaticert $daticert): ?array
    {
        $type = ReceiptType::fromDaticert($daticert->type, $daticert->error);

        if ($type === null) {
            return null;
        }

        return [
            'type' => $type,
            'attributes' => [
                'identifier' => $daticert->identifier, 'issuer' => $daticert->issuer, 'delivery_mode' => $daticert->receiptMode,
                'error_code' => $daticert->error !== 'nessuno' ? $daticert->error : null, 'daticert' => $daticert->toArray(),
            ],
        ];
    }

    /**
     * The message shows its latest receipt (the legal state of the notification).
     */
    public function refreshStatus(CertifiedMessage $message): void
    {
        $latest = CertifiedReceipt::query()->where('certified_message_id', $message->getKey())->orderByDesc('issued_at')->orderByDesc('created_at')->first();
        $message->forceFill(['receipt_status' => $latest?->receipt_type->value])->save();
    }
}
