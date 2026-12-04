<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Infrastructure\Gateways;

use App\Contracts\Sandbox\SandboxGuard;
use Modules\SwissEbill\Application\Dto\GatewayConnectionResult;
use Modules\SwissEbill\Application\Dto\GatewayReceipt;
use Modules\SwissEbill\Application\Dto\GatewaySubmission;
use Modules\SwissEbill\Application\Dto\ParticipantLookupCriteria;
use Modules\SwissEbill\Application\Dto\ParticipantRecord;
use Modules\SwissEbill\Application\Ports\EbillGatewayInterface;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * The eBill gateway of a sandbox or demo tenant (Mod 105 sink-hole): the simulator answers every call, and what would have been transmitted to the
 * network is kept in the sink-hole log. It is used even in production, because the tenant is a sandbox and nothing may leave it.
 */
final class SinkholeEbillGateway implements EbillGatewayInterface
{
    public function __construct(private readonly SandboxEbillGateway $simulator, private readonly SandboxGuard $guard) {}

    public function testConnection(EbillSetting $setting): GatewayConnectionResult
    {
        return $this->simulator->testConnection($setting);
    }

    public function lookupParticipant(EbillSetting $setting, ParticipantLookupCriteria $criteria): ?ParticipantRecord
    {
        return $this->simulator->lookupParticipant($setting, $criteria);
    }

    public function submit(EbillSetting $setting, GatewaySubmission $submission): GatewayReceipt
    {
        $this->guard->capture('ebill', 'ebill:'.$submission->recipientId, $submission->invoiceNumber, [
            'biller_id' => $submission->billerId,
            'recipient_id' => $submission->recipientId,
            'channel_type' => $submission->channelType->value,
            'invoice_number' => $submission->invoiceNumber,
            'xml_sha256' => $submission->xmlSha256,
            'xml' => mb_substr($submission->xml, 0, 20000),
        ]);

        return $this->simulator->submit($setting, $submission);
    }

    public function recall(EbillSetting $setting, string $sixTransactionId): void
    {
        $this->simulator->recall($setting, $sixTransactionId);
    }

    public function fetchStatus(EbillSetting $setting, string $sixTransactionId): array
    {
        return $this->simulator->fetchStatus($setting, $sixTransactionId);
    }
}
