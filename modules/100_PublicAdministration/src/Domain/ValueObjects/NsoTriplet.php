<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\ValueObjects;

/**
 * The NSO identification triplet that follows an order into the invoice (MEF / RGS technical rules): the identifier of the order (IdDocumento), its issue date
 * (Data, YYYY-MM-DD) and the agreement code (CodiceCommessaConvenzione). The agreement code is delimited by "#": it carries the commessa of the order when the
 * order states one, otherwise the endpoint of the buyer that issued it.
 */
final readonly class NsoTriplet
{
    public function __construct(
        public string $orderId,
        public string $issueDate,
        public ?string $endpointId,
        public ?string $commessa = null,
    ) {}

    /**
     * The value of CodiceCommessaConvenzione, "#<code>#", null when the order states neither a commessa nor an endpoint.
     */
    public function agreementCode(): ?string
    {
        $code = $this->commessa !== null && trim($this->commessa) !== '' ? trim($this->commessa) : trim((string) $this->endpointId);

        if ($code === '') {
            return null;
        }

        return mb_substr('#'.trim($code, '#').'#', 0, 100);
    }

    /**
     * The compact form stored on the order and shown to the user: "<id>|<date>|<agreement code>".
     */
    public function toString(): string
    {
        return $this->orderId.'|'.$this->issueDate.'|'.($this->agreementCode() ?? '');
    }
}
