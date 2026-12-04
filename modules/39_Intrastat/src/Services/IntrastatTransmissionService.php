<?php

declare(strict_types=1);

namespace Modules\Intrastat\Services;

use Illuminate\Support\Carbon;
use Modules\Intrastat\Enums\DeclarationStatus;
use Modules\Intrastat\Models\IntrastatDeclaration;
use Modules\Intrastat\Models\IntrastatTransmission;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;
use Modules\Intrastat\Transmission\TransmissionChannelManager;

/**
 * Writes the telematic file of a validated INTRA list and delivers it through a transmission channel. Every attempt is
 * recorded. A channel that returns a protocol marks the list as submitted; one that only drops the file leaves it
 * validated until the protocol of the receipt is recorded with the submit action.
 */
final readonly class IntrastatTransmissionService
{
    private const string EntratelUserCode = 'ZENT';

    private const int EntratelSiteProgressive = 1;

    public function __construct(
        private DeclarationValidator $validator,
        private TelematicFileWriter $writer,
        private TransmissionChannelManager $channels,
    ) {}

    /**
     * @param  array{file_channel: string, user_code?: string|null, customs_section_code: string, sender_code?: string|null, site_progressive?: int|string|null, transmission_date?: string|null, sequence?: string|null}  $header
     *
     * @throws IntrastatTransmissionException when the list is not ready or the channel fails (the failed attempt is recorded)
     */
    public function transmit(IntrastatDeclaration $declaration, array $header, ?string $channelCode, ?string $actorId): IntrastatTransmission
    {
        if ($declaration->status !== DeclarationStatus::Validated) {
            throw new IntrastatTransmissionException('Only a validated list can be transmitted.', 422);
        }

        $errors = $this->validator->validate($declaration);

        if ($errors !== []) {
            throw new IntrastatTransmissionException(count($errors).' validation error(s) must be corrected before the list can be transmitted.', 422);
        }

        $isEntratel = $header['file_channel'] === 'entratel';
        $userCode = $isEntratel ? self::EntratelUserCode : strtoupper((string) $header['user_code']);
        $fileName = TelematicFileWriter::fileName($userCode, Carbon::parse($header['transmission_date'] ?? now()), (string) ($header['sequence'] ?? '01'));
        $content = $this->writer->write([$declaration], [
            'user_code' => $userCode, 'file_name' => $fileName, 'customs_section_code' => $header['customs_section_code'],
            'sender_code' => strtoupper((string) ($header['sender_code'] ?? $declaration->presenterVatNumber())),
            'site_progressive' => $isEntratel ? self::EntratelSiteProgressive : (int) $header['site_progressive'],
        ]);

        $channel = $this->channels->channel($channelCode);
        $attempt = new IntrastatTransmission([
            'declaration_id' => $declaration->id, 'channel' => $channel->name(), 'file_name' => $fileName, 'content_sha256' => hash('sha256', $content),
            'attempted_at' => now(), 'attempted_by' => $actorId,
        ]);
        $attempt->tenant_id = $declaration->tenant_id;

        try {
            $receipt = $channel->transmit($fileName, $content);
        } catch (IntrastatTransmissionException $exception) {
            $attempt->status = IntrastatTransmission::Failed;
            $attempt->detail = mb_substr($exception->getMessage(), 0, 500);
            $attempt->save();

            throw $exception;
        }

        $attempt->status = $receipt->protocolNumber === null ? IntrastatTransmission::Delivered : IntrastatTransmission::Sent;
        $attempt->protocol_number = $receipt->protocolNumber;
        $attempt->detail = mb_substr($receipt->detail, 0, 500);
        $attempt->save();

        $declaration->forceFill(['last_export_file_name' => $fileName, 'last_exported_at' => now()]);

        if ($receipt->protocolNumber !== null) {
            $declaration->forceFill(['status' => DeclarationStatus::Submitted, 'protocol_number' => $receipt->protocolNumber, 'submitted_at' => now(), 'submitted_by' => $actorId]);
        }

        $declaration->save();

        return $attempt;
    }
}
