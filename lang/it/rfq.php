<?php

declare(strict_types=1);

return [
    'mail' => [
        'invitation_subject' => 'Richiesta di Offerta :number — :title',
        'invitation_greeting' => 'Gentile :supplier,',
        'invitation_intro' => ':buyer vi ha invitato a presentare un\'offerta per la Richiesta di Offerta (RDO) :number (:title).',
        'invitation_deadline' => 'Scadenza presentazione offerte: :deadline (UTC).',
        'invitation_cta' => 'Apri Portale Offerte',
        'invitation_outro' => 'Questo collegamento sicuro è personale per la vostra azienda e scade automaticamente al termine della gara.',

        'deadline_extended_subject' => 'Proroga Scadenza: RDO :number — :title',
        'deadline_extended_body' => 'La scadenza per la RDO :number (:title) emessa da :buyer è stata prorogata al :deadline (UTC).',

        'award_subject' => 'Notifica di Aggiudicazione: RDO :number — :title',
        'award_greeting' => 'Congratulazioni :supplier,',
        'award_body_full' => ':buyer vi ha aggiudicato l\'intera fornitura relativa alla RDO :number (:title).',
        'award_body_partial' => ':buyer vi ha aggiudicato alcune posizioni della RDO :number (:title).',
        'award_po_numbers' => 'Ordini d\'acquisto generati: :orders',

        'regret_subject' => 'Esito Gara: RDO :number — :title',
        'regret_greeting' => 'Gentile :supplier,',
        'regret_body' => 'Vi ringraziamo per aver partecipato alla RDO :number (:title) emessa da :buyer. Dopo un\'attenta valutazione, la fornitura è stata assegnata a un altro fornitore. Confidiamo in future collaborazioni.',

        'cancelled_subject' => 'Avviso di Annullamento: RDO :number — :title',
        'cancelled_body' => 'Vi informiamo che la Richiesta di Offerta :number (:title) emessa da :buyer è stata annullata.',
        'cancelled_reason' => 'Motivazione: :reason',
    ],

    'errors' => [
        'status_not_awardable' => 'Una RdO nello stato :status non può essere aggiudicata.',
        'sealed_until_deadline' => 'Le offerte restano sigillate fino alla scadenza del termine di presentazione.',
        'bid_not_submitted' => 'L\'offerta del fornitore selezionata non appartiene a questa RdO o non è stata presentata.',
        'bid_without_quoted_lines' => 'L\'offerta vincente non contiene righe quotate.',
        'split_requires_allocation' => 'L\'aggiudicazione divisa richiede almeno un\'assegnazione di riga.',
        'duplicate_split_line' => 'Riga RdO :line duplicata nella ripartizione dell\'aggiudicazione.',
        'line_not_in_rfq' => 'La riga RdO :line non appartiene a questa RdO.',
        'bid_line_not_submitted' => 'La riga d\'offerta :line non appartiene a un\'offerta presentata di questa RdO.',
        'bid_line_mismatch' => 'La riga d\'offerta non corrisponde alla riga RdO indicata.',
        'no_bid_line_award' => 'Non è possibile aggiudicare una riga contrassegnata come "Nessuna offerta".',
        'bid_expired' => 'L\'offerta del fornitore selezionata è scaduta e non può essere aggiudicata.',
        'status_not_cancellable' => 'Una RdO nello stato :status non può essere annullata.',
        'no_open_requisition_lines' => 'Le richieste selezionate non hanno più righe aperte da quotare.',
        'lines_required' => 'Una richiesta di offerta richiede almeno una riga.',
        'decline_rfq_closed' => 'Questa RdO non può più essere rifiutata.',
        'decline_invitation_closed' => 'Questo invito non può più essere rifiutato.',
        'status_cannot_extend' => 'Una RdO nello stato :status non può prorogare la scadenza.',
        'new_deadline_not_future' => 'La nuova scadenza di presentazione deve essere nel futuro.',
        'new_deadline_not_later' => 'La nuova scadenza di presentazione deve essere successiva a quella attuale.',
        'status_not_publishable' => 'Una RdO nello stato :status non può essere pubblicata.',
        'publish_lines_required' => 'Prima di pubblicare una RdO è necessaria almeno una riga.',
        'publish_suppliers_required' => 'Prima di pubblicare una RdO occorre invitare almeno un fornitore qualificato.',
        'publish_deadline_future' => 'La scadenza di presentazione deve essere nel futuro.',
        'invited_supplier_missing' => 'Anagrafica del fornitore invitato mancante.',
        'rfq_not_found' => 'Nessuna RdO trovata per l\'invito.',
        'not_open_for_bidding' => 'Questa RdO non è più aperta alle offerte.',
        'submission_deadline_passed' => 'La scadenza di presentazione per questa RdO è trascorsa.',
        'invitation_not_eligible' => 'Questo invito non consente più di presentare offerte.',
        'bid_revert_forbidden' => 'Un\'offerta presentata non può tornare in bozza; presenta invece una revisione.',
        'bid_line_foreign' => 'La riga d\'offerta :index fa riferimento a una riga che non appartiene a questa RdO.',
        'bid_line_duplicate' => 'Riga RdO :line duplicata nell\'offerta.',
        'unit_price_required' => 'Per le righe quotate è richiesto un prezzo unitario valido e non negativo.',
        'bid_requires_quoted_line' => 'Per presentare un\'offerta occorre quotare almeno una riga. Se non puoi offrire, usa il rifiuto.',
        'bidding_window_closed' => 'La finestra di presentazione delle offerte per questa RdO è chiusa.',
        'status_not_updatable' => 'Una RdO nello stato :status non può essere modificata.',
        'suppliers_required' => 'Occorre selezionare almeno un fornitore qualificato.',
        'requisition_not_found' => 'La richiesta di acquisto :id non è stata trovata in questo tenant.',
        'requisition_not_approved' => 'La richiesta di acquisto :number deve essere approvata prima di creare una RdO.',
        'requisition_line_exhausted' => 'La riga di richiesta :line non ha più quantità da quotare.',
        'requisition_line_foreign' => 'La riga di richiesta :id non appartiene alle richieste approvate selezionate.',
        'source_line_not_found' => 'La riga di richiesta di origine :id non è stata trovata.',
        'quantity_exceeds_remaining' => 'La quantità quotata supera la quantità residua da quotare per la riga di richiesta \':line\'.',
    ],

    'evaluation_weights' => [
        'range' => 'Ogni peso di valutazione deve essere compreso tra 0 e 100.',
        'sum' => 'I pesi di valutazione (prezzo, tempi di consegna, valutazione fornitore, condizioni di pagamento) devono sommare a 100.',
    ],

    'notifications' => [
        'invitation_title' => 'Nuova richiesta di offerta :number',
        'invitation_body' => ':buyer ti ha invitato a presentare un\'offerta per :number (:title). Scadenza di presentazione: :deadline (UTC).',
    ],
];
